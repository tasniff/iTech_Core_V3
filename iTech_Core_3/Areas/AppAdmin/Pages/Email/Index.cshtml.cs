using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using MailKit.Net.Imap;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using iTech.Data;
using MailKit;
using MailKit.Search;
using System.Threading;
using Google.Apis.Util.Store;
using MimeKit;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using Google.Apis.Util;

namespace iTech.Areas.AppAdmin.Pages.Email
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }


        public async void OnGet()
        {

            var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                new ClientSecrets
                {
                    ClientId = "323670879772-n1dnum1e61ecoermb607ieg2fdbsri1n.apps.googleusercontent.com",
                    ClientSecret = "zA0ISBnH4LvRq8Ch73kBEJge"
                },
                new[] { "https://mail.google.com/" },
                "support@ubidog.com",
                CancellationToken.None
            );

            if (credential.Token.IsExpired(SystemClock.Default))
            {
                await credential.RefreshTokenAsync(CancellationToken.None);
            }

            using (var mailclient = new ImapClient())
            {

                mailclient.Connect("imap.gmail.com", 993, true);

                var oauth2 = new SaslMechanismOAuth2("support@ubidog.com", credential.Token.AccessToken);
                mailclient.Authenticate(oauth2);

                mailclient.Inbox.Open(FolderAccess.ReadWrite);

                var folder = mailclient.Inbox;

                var uids = folder.Search(SearchQuery.NotSeen);

                foreach (var uid in uids)
                {
                    MailboxAddress fromaddress = null;

                    var message = mailclient.Inbox.GetMessage(uid);

                    List<string> processlist = new List<string>
                    {
                        "tsniff@ubidog.com",
                        "jharrison@ubidog.com",
                        "troy.sniff@gmail.com",

                    };


                    bool create_ticket = false;


                    foreach (var a in message.From.Mailboxes)
                    {
                        fromaddress = a;
                        if (processlist.Contains(a.Address)) create_ticket = true;

                        break;
                    }

                    var gmessage = new GmailMessage
                    {
                        MessageId = message.MessageId,
                        Date = message.Date.DateTime,
                        Subject = message.Subject,
                        TextBody = message.TextBody,
                        HtmlBody = message.HtmlBody
                    };


                    if (String.IsNullOrWhiteSpace(gmessage.TextBody))
                    {
                        if (String.IsNullOrWhiteSpace(gmessage.HtmlBody))
                        {
                            gmessage.TextBody = "<----- MESSAGE BODY EMPTY ----->";
                        }
                        else
                        {
                            gmessage.TextBody = System.Net.WebUtility.HtmlEncode(gmessage.HtmlBody);
                        }
                    }

                    if (String.IsNullOrWhiteSpace(gmessage.Subject))
                    {
                        gmessage.Subject = "<----- SUBJECT EMPTY ----->";
                    }

                    gmessage.Domain = new MailAddress(fromaddress.Address).Host;

                    gmessage.From = String.Join(",", message.From.Mailboxes.ToArray().Distinct());

                    gmessage.To = String.Join(",", message.To.Mailboxes.ToArray().Distinct());

                    gmessage.Cc = String.Join(",", message.Cc.Mailboxes.ToArray().Distinct());

                    gmessage.References = String.Join(",", message.References.ToArray());

                    int clientId = 0;
                    int ticketId = 0;
                    int noteId = 0;

                    #region Check Existing Notes for References
                    ticketId = new Global(_context).CheckReferences(message.References.ToList());
                    #endregion

                    if (ticketId > 0)
                    {
                        #region Add to ticket if references matche existing note
                        gmessage.ClientTicketId = ticketId;

                        if (create_ticket)
                        {
                            ClientTicketNote note = new ClientTicketNote();
                            note.ClientTicketId = ticketId;
                            note.MessageId = gmessage.MessageId;
                            note.Date = gmessage.Date;
                            note.From = gmessage.From;
                            note.To = gmessage.To;
                            note.Cc = gmessage.Cc;
                            note.Summary = gmessage.Subject;
                            note.Note = gmessage.TextBody;
                            noteId = new Global(_context).TicketNoteCreate(note);

                            folder.AddFlags(uid, MessageFlags.Seen, true);

                        }
                        #endregion
                    }
                    else
                    {
                        if (!String.IsNullOrEmpty(gmessage.Domain))
                        {

                            clientId = new Global(_context).GetClientIdFromDomain(gmessage.Domain);

                            if (clientId > 0)
                            {
                                gmessage.ClientId = clientId;

                                if (create_ticket)
                                {

                                    ClientTicket ticket = new ClientTicket();
                                    ticket.ClientId = gmessage.ClientId;
                                    ticket.IssueDate = gmessage.Date;
                                    ticket.Name = gmessage.Subject;
                                    ticketId = new Global(_context).TicketCreate(ticket);

                                    if (ticketId > 0)
                                    {

                                        gmessage.ClientTicketId = ticketId;

                                        ClientTicketNote note = new ClientTicketNote();
                                        note.ClientTicketId = ticketId;
                                        note.MessageId = gmessage.MessageId;
                                        note.Date = gmessage.Date;
                                        note.From = gmessage.From;
                                        note.To = gmessage.To;
                                        note.Cc = gmessage.Cc;
                                        note.Summary = gmessage.Subject;
                                        note.Note = gmessage.TextBody;
                                        noteId = new Global(_context).TicketNoteCreate(note);

                                        folder.AddFlags(uid, MessageFlags.Seen, true);


                                    }
                                }
                            }

                        }

                    }



                    this.Messages.Add(gmessage);




                    // write the message to a file
                    //message.WriteTo(string.Format("{0}.eml", uid));
                }

                mailclient.Disconnect(true);
            }
        }

        public List<GmailMessage> Messages { get; set; } = new List<GmailMessage>();


    }
}

