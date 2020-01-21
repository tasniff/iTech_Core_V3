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

        public List<GmailMessage> InBoxMessages { get; set; } = new List<GmailMessage>();
        public List<GmailMessage> SentMessages { get; set; } = new List<GmailMessage>();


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

            ReadInBox(credential);
            ReadSent(credential);

        }

        public void ReadInBox(UserCredential credential)
        {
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

                    ClientTicketEmailDataAccessLayer emaildal = new ClientTicketEmailDataAccessLayer(_context);
                    ClientDataAccessLayer clientdal = new ClientDataAccessLayer(_context);


                    var message = mailclient.Inbox.GetMessage(uid);

                    var gmessage = new GmailMessage
                    {
                        MessageId = message.MessageId,
                        Date = message.Date.DateTime.AddHours(-8),
                        Subject = message.Subject
                    };

                    var attachments = message.Attachments.ToList();

                    if (attachments.Any())
                    {
                        // Only multipart mails can have attachments
                        var multipart = message.Body as Multipart;
                        if (multipart != null)
                        {
                            foreach (var attachment in attachments)
                            {
                                multipart.Remove(attachment);
                            }
                        }
                        message.Body = multipart;
                    }

                    List<string> ubidogEmailList = new List<string>
                    {
                        "tsniff@ubidog.com",
                        "jharrison@ubidog.com",
                        "support@ubidog.com",
                        "troy.sniff@gmail.com"

                    };


                    bool create_ticket = true;

                    MailboxAddress fromaddress = null;
                    foreach (var a in message.From.Mailboxes)
                    {
                        fromaddress = a;
                        //if (processlist.Contains(a.Address)) create_ticket = true;
                        break;
                    }
                    MailboxAddress toaddress = null;
                    foreach (var a in message.To.Mailboxes)
                    {
                        toaddress = a;
                        //if (processlist.Contains(a.Address)) create_ticket = true;
                        break;
                    }

                    //create_ticket = true;



                    //if (String.IsNullOrWhiteSpace(gmessage.TextBody))
                    //{
                    //    if (String.IsNullOrWhiteSpace(gmessage.HtmlBody))
                    //    {
                    //        gmessage.TextBody = "<----- MESSAGE BODY EMPTY ----->";
                    //    }
                    //    else
                    //    {
                    //        gmessage.TextBody = System.Net.WebUtility.HtmlEncode(gmessage.HtmlBody);
                    //    }
                    //}

                    gmessage.Subject = message.Subject;

                    gmessage.Body = message.Body.ToString();

                    gmessage.TextBody = message.TextBody;

                    if (message.HtmlBody.Length > 0)
                    {
                        gmessage.HtmlBody = System.Net.WebUtility.HtmlEncode(gmessage.HtmlBody);
                    }



                    //if (String.IsNullOrWhiteSpace(gmessage.Subject))
                    //{
                    //    gmessage.Subject = "<----- SUBJECT EMPTY ----->";
                    //}

                    if (ubidogEmailList.Contains(fromaddress.Address))
                    {
                        gmessage.Domain = new MailAddress(toaddress.Address).Host;
                    }
                    else
                    {
                        gmessage.Domain = new MailAddress(fromaddress.Address).Host;
                    }




                    gmessage.From = String.Join(",", message.From.Mailboxes.ToArray().Distinct());

                    gmessage.To = String.Join(",", message.To.Mailboxes.ToArray().Distinct());

                    gmessage.Cc = String.Join(",", message.Cc.Mailboxes.ToArray().Distinct());

                    gmessage.ReplyTo = String.Join(",", message.ReplyTo.Mailboxes.ToArray().Distinct());

                    gmessage.References = String.Join(",", message.References.ToArray());

                    gmessage.XPriority = message.XPriority.ToString();
                    gmessage.Priority = message.Priority.ToString();
                    gmessage.Importance = message.Importance.ToString();
                    gmessage.Headers = message.Headers.ToString();
                    gmessage.Sender = message.Sender != null ? message.Sender.ToString() : String.Empty;
                    gmessage.MimeVersion = message.MimeVersion.ToString();

                    // Check if message exists.  If so, mark read and move on.
                    // ------------------------------------------------------
                    if (emaildal.CheckEmailExists(message.MessageId))
                    {
                        gmessage.AddResult = "Skipped - Message Already Exists";
                        this.InBoxMessages.Add(gmessage);

                        //folder.AddFlags(uid, MessageFlags.Seen, true);
                        continue;
                    }
                    // ------------------------------------------------------


                    int clientId = 0;
                    int ticketId = 0;
                    int noteId = 0;

                    // Check Existing Notes for References
                    // ------------------------------------------------------
                    ticketId = emaildal.CheckReferences(message.References.ToList());
                    // ------------------------------------------------------

                    #region Add to ticket if references match existing note
                    if (ticketId > 0)
                    {
                        gmessage.ClientTicketId = ticketId;

                        if (create_ticket)
                        {
                            try
                            {
                                ClientTicketEmail email = new ClientTicketEmail();

                                email.ClientTicketId = ticketId;
                                email.MessageId = gmessage.MessageId;
                                email.Date = gmessage.Date;
                                email.From = gmessage.From;
                                email.To = gmessage.To;
                                email.Cc = gmessage.Cc;
                                email.Subject = gmessage.Subject;
                                email.Body = gmessage.Body;
                                email.Priority = gmessage.Priority;
                                email.XPriority = gmessage.XPriority;
                                email.Importance = gmessage.Importance;
                                email.ReplyTo = gmessage.ReplyTo;
                                email.Body = gmessage.Body;
                                email.HtmlBody = gmessage.HtmlBody;
                                email.TextBody = gmessage.TextBody;
                                email.References = gmessage.References;
                                email.Headers = gmessage.Headers;
                                email.Sender = gmessage.Sender;
                                email.MimeVersion = gmessage.MimeVersion;

                                noteId = emaildal.AddEmail(email);

                                gmessage.AddResult = "Added New - Existing Ticket";
                                folder.AddFlags(uid, MessageFlags.Seen, true);

                            }
                            catch
                            {
                                gmessage.AddResult = "Existing Not Added - Catch While Adding";
                            }

                        }
                        else
                        {
                            gmessage.AddResult = "Existing Not Added - Create Flag False";
                        }

                        this.InBoxMessages.Add(gmessage);
                        continue;

                    }
                    #endregion

                    #region Skip due to cannot determine domain
                    if (String.IsNullOrEmpty(gmessage.Domain))
                    {
                        gmessage.AddResult = "Skipped - Could Not Determine Domain";
                        this.InBoxMessages.Add(gmessage);
                        continue;
                    }
                    #endregion


                    #region Check if client
                    clientId = clientdal.GetClientIdFromDomain(gmessage.Domain);
                    #endregion

                    #region Skipped due to not a client
                    if (clientId == 0)
                    {
                        gmessage.AddResult = "Skipped - Not A Client";
                        this.InBoxMessages.Add(gmessage);
                        continue;
                    }
                    #endregion

                    gmessage.ClientId = clientId;

                    if (create_ticket)
                    {
                        ClientTicketDataAccessLayer ticketdal = new ClientTicketDataAccessLayer(_context);

                        ClientTicket ticket = new ClientTicket();
                        ticket.ClientId = gmessage.ClientId;
                        ticket.IssueDate = gmessage.Date;
                        ticket.Name = gmessage.Subject;

                        ticketId = ticketdal.AddTicket(ticket);

                        if (ticketId > 0)
                        {

                            gmessage.ClientTicketId = ticketId;

                            ClientTicketEmail email = new ClientTicketEmail();

                            email.ClientTicketId = ticketId;
                            email.MessageId = gmessage.MessageId;
                            email.Date = gmessage.Date;
                            email.From = gmessage.From;
                            email.To = gmessage.To;
                            email.Cc = gmessage.Cc;
                            email.Subject = gmessage.Subject;
                            email.Body = gmessage.Body;
                            email.Priority = gmessage.Priority;
                            email.XPriority = gmessage.XPriority;
                            email.Importance = gmessage.Importance;
                            email.ReplyTo = gmessage.ReplyTo;
                            email.Body = gmessage.Body;
                            email.HtmlBody = gmessage.HtmlBody;
                            email.TextBody = gmessage.TextBody;
                            email.References = gmessage.References;
                            email.Headers = gmessage.Headers;
                            email.Sender = gmessage.Sender;
                            email.MimeVersion = gmessage.MimeVersion;

                            noteId = emaildal.AddEmail(email);

                            gmessage.AddResult = "Added New - New Ticket";

                            folder.AddFlags(uid, MessageFlags.Seen, true);
                        }
                    }
                    else
                    {
                        gmessage.AddResult = "New Not Added - Create Flag False";
                    }





                    this.InBoxMessages.Add(gmessage);




                    // write the message to a file
                    //message.WriteTo(string.Format("{0}.eml", uid));
                }

                mailclient.Disconnect(true);
            }
        }

        public void ReadSent(UserCredential credential)
        {
            using (var mailclient = new ImapClient())
            {

                mailclient.Connect("imap.gmail.com", 993, true);

                var oauth2 = new SaslMechanismOAuth2("support@ubidog.com", credential.Token.AccessToken);
                mailclient.Authenticate(oauth2);

                //mailclient.Inbox.Open(FolderAccess.ReadWrite);

                var folder = mailclient.GetFolder(MailKit.SpecialFolder.Sent);

                folder.Open(FolderAccess.ReadWrite);

                var uids = folder.Search(SearchQuery.NotSeen);

                foreach (var uid in uids)
                {

                    ClientTicketEmailDataAccessLayer emaildal = new ClientTicketEmailDataAccessLayer(_context);
                    //ClientDataAccessLayer clientdal = new ClientDataAccessLayer(_context);

                    //MailboxAddress fromaddress = null;

                    var message = folder.GetMessage(uid);

                    var gmessage = new GmailMessage
                    {
                        MessageId = message.MessageId,
                        Date = message.Date.DateTime.AddHours(-1),
                        Subject = message.Subject
                    };

                    var attachments = message.Attachments.ToList();

                    if (attachments.Any())
                    {
                        // Only multipart mails can have attachments
                        var multipart = message.Body as Multipart;
                        if (multipart != null)
                        {
                            foreach (var attachment in attachments)
                            {
                                multipart.Remove(attachment);
                            }
                        }
                        message.Body = multipart;
                    }

                    bool create_ticket = true;

                    gmessage.Subject = message.Subject;

                    gmessage.Body = message.Body.ToString();

                    gmessage.TextBody = message.TextBody;

                    if (message.HtmlBody.Length > 0)
                    {
                        gmessage.HtmlBody = System.Net.WebUtility.HtmlEncode(gmessage.HtmlBody);
                    }

                    //gmessage.Domain = new MailAddress(fromaddress.Address).Host;

                    gmessage.From = String.Join(",", message.From.Mailboxes.ToArray().Distinct());

                    gmessage.To = String.Join(",", message.To.Mailboxes.ToArray().Distinct());

                    gmessage.Cc = String.Join(",", message.Cc.Mailboxes.ToArray().Distinct());

                    gmessage.ReplyTo = String.Join(",", message.ReplyTo.Mailboxes.ToArray().Distinct());

                    gmessage.References = String.Join(",", message.References.ToArray());

                    gmessage.XPriority = message.XPriority.ToString();
                    gmessage.Priority = message.Priority.ToString();
                    gmessage.Importance = message.Importance.ToString();
                    gmessage.Headers = message.Headers.ToString();
                    gmessage.Sender = message.Sender != null ? message.Sender.ToString() : String.Empty;
                    gmessage.MimeVersion = message.MimeVersion.ToString();

                    // Check if message exists.  If so, mark read and move on.
                    // ------------------------------------------------------
                    if (emaildal.CheckEmailExists(message.MessageId))
                    {
                        gmessage.AddResult = "Skipped - Message Already Exists";
                        this.InBoxMessages.Add(gmessage);

                        //folder.AddFlags(uid, MessageFlags.Seen, true);
                        continue;
                    }
                    // ------------------------------------------------------


                    int ticketId = 0;
                    int noteId = 0;

                    // Check Existing Notes for References
                    // ------------------------------------------------------
                    ticketId = emaildal.CheckReferences(message.References.ToList());
                    // ------------------------------------------------------

                    if (ticketId == 0)
                    {
                        gmessage.AddResult = "Skipped - Not A Response To An Existing Ticket";
                        this.SentMessages.Add(gmessage);
                        folder.AddFlags(uid, MessageFlags.Seen, true);
                        continue;
                    }

                    #region Add to ticket if references match existing note
                    gmessage.ClientTicketId = ticketId;

                    if (create_ticket)
                    {
                        try
                        {
                            ClientTicketEmail email = new ClientTicketEmail();

                            email.ClientTicketId = ticketId;
                            email.MessageId = gmessage.MessageId;
                            email.Date = gmessage.Date;
                            email.From = gmessage.From;
                            email.To = gmessage.To;
                            email.Cc = gmessage.Cc;
                            email.Subject = gmessage.Subject;
                            email.Body = gmessage.Body;
                            email.Priority = gmessage.Priority;
                            email.XPriority = gmessage.XPriority;
                            email.Importance = gmessage.Importance;
                            email.ReplyTo = gmessage.ReplyTo;
                            email.Body = gmessage.Body;
                            email.HtmlBody = gmessage.HtmlBody;
                            email.TextBody = gmessage.TextBody;
                            email.References = gmessage.References;
                            email.Headers = gmessage.Headers;
                            email.Sender = gmessage.Sender;
                            email.MimeVersion = gmessage.MimeVersion;

                            noteId = emaildal.AddEmail(email);

                            gmessage.AddResult = "Added New - Existing Ticket";
                            folder.AddFlags(uid, MessageFlags.Seen, true);

                        }
                        catch
                        {
                            gmessage.AddResult = "Existing Not Added - Catch While Adding";
                        }

                    }
                    else
                    {
                        gmessage.AddResult = "Existing Not Added - Create Flag False";
                    }

                    this.SentMessages.Add(gmessage);

                    folder.AddFlags(uid, MessageFlags.Seen, true);

                    continue;
                    #endregion



                    //#region Skip due to cannot determine domain
                    //if (String.IsNullOrEmpty(gmessage.Domain))
                    //{
                    //    gmessage.AddResult = "Skipped - Could Not Determine Domain";
                    //    this.InBoxMessages.Add(gmessage);
                    //    continue;
                    //}
                    //#endregion


                    //#region Check if client
                    //clientId = clientdal.GetClientIdFromDomain(gmessage.Domain);
                    //#endregion

                    //#region Skipped due to not a client
                    //if (clientId == 0)
                    //{
                    //    gmessage.AddResult = "Skipped - Not A Client";
                    //    this.InBoxMessages.Add(gmessage);
                    //    continue;
                    //}
                    //#endregion

                    //gmessage.ClientId = clientId;

                    //if (create_ticket)
                    //{
                    //    ClientTicketDataAccessLayer ticketdal = new ClientTicketDataAccessLayer(_context);

                    //    ClientTicket ticket = new ClientTicket();
                    //    ticket.ClientId = gmessage.ClientId;
                    //    ticket.IssueDate = gmessage.Date;
                    //    ticket.Name = gmessage.Subject;

                    //    ticketId = ticketdal.AddTicket(ticket);

                    //    if (ticketId > 0)
                    //    {

                    //        gmessage.ClientTicketId = ticketId;

                    //        ClientTicketEmail email = new ClientTicketEmail();

                    //        email.ClientTicketId = ticketId;
                    //        email.MessageId = gmessage.MessageId;
                    //        email.Date = gmessage.Date;
                    //        email.From = gmessage.From;
                    //        email.To = gmessage.To;
                    //        email.Cc = gmessage.Cc;
                    //        email.Subject = gmessage.Subject;
                    //        email.Body = gmessage.Body;
                    //        email.Priority = gmessage.Priority;
                    //        email.XPriority = gmessage.XPriority;
                    //        email.Importance = gmessage.Importance;
                    //        email.ReplyTo = gmessage.ReplyTo;
                    //        email.Body = gmessage.Body;
                    //        email.HtmlBody = gmessage.HtmlBody;
                    //        email.TextBody = gmessage.TextBody;
                    //        email.References = gmessage.References;
                    //        email.Headers = gmessage.Headers;
                    //        email.Sender = gmessage.Sender;
                    //        email.MimeVersion = gmessage.MimeVersion;

                    //        noteId = emaildal.AddEmail(email);

                    //        gmessage.AddResult = "Added New - New Ticket";

                    //        folder.AddFlags(uid, MessageFlags.Seen, true);
                    //    }
                    //}
                    //else
                    //{
                    //    gmessage.AddResult = "New Not Added - Create Flag False";
                    //}





                    //this.InBoxMessages.Add(gmessage);




                    // write the message to a file
                    //message.WriteTo(string.Format("{0}.eml", uid));
                }

                mailclient.Disconnect(true);
            }
        }

    }
}

