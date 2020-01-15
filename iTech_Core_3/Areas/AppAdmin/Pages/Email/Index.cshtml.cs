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
            //UserCredential credential;
            //string[] scopes = new string[] { "https://mail.google.com/" }; // user basic profile

            ////Read client id and client secret from Web config file

            //var certificate = new X509Certificate2(@"C:\path\to\certificate.p12", "password", X509KeyStorageFlags.Exportable);
            //var credential = new ServiceAccountCredential(new ServiceAccountCredential
            //    .Initializer("your-developer-id@developer.gserviceaccount.com")
            //{
            //    // Note: other scopes can be found here: https://developers.google.com/gmail/api/auth/scopes
            //    Scopes = new[] { "https://mail.google.com/" },
            //    User = "user@gmail.com" // this is the user's GMail account email address
            //}.FromCertificate(certificate));

            //bool result = await credential.RequestAccessTokenAsync(CancellationToken.None);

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

            //var secrets = new ClientSecrets
            //{
            //    ClientId = "323670879772-n1dnum1e61ecoermb607ieg2fdbsri1n.apps.googleusercontent.com",
            //    ClientSecret = "zA0ISBnH4LvRq8Ch73kBEJge"
            //};

            //var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(secrets, new[] { "https://mail.google.com/" }, "support@ubidog.com", CancellationToken.None);

            if (credential.Token.IsExpired(SystemClock.Default))
            {
                await credential.RefreshTokenAsync(CancellationToken.None);
            }

            using (var mailclient = new ImapClient())
            {

                List<GmailMessage> messages = new List<GmailMessage>();
                List<string> toList = new List<string>();
                List<string> fromList = new List<string>();


                mailclient.Connect("imap.gmail.com", 993, true);

                var oauth2 = new SaslMechanismOAuth2("support@ubidog.com", credential.Token.AccessToken);
                mailclient.Authenticate(oauth2);

                mailclient.Inbox.Open(FolderAccess.ReadOnly);

                var folder = mailclient.Inbox;

                var uids = folder.Search(SearchQuery.NotSeen);

                foreach (var uid in uids)
                {
                    MailboxAddress fromaddress = null;

                    var message = mailclient.Inbox.GetMessage(uid);

                    var gmessage = new GmailMessage
                    {
                        MessageId = message.MessageId,
                        Date = message.Date.DateTime,
                        Subject = message.Subject,
                        TextBody = message.TextBody,
                        HtmlBody = message.HtmlBody
                    };

                    foreach (var a in message.From.Mailboxes)
                    {
                        fromaddress = a;
                        break;
                    }

                    foreach (var a in message.To.Mailboxes)
                    {
                        if (!toList.Contains(a.ToString())) toList.Add(a.ToString());
                    }

                    gmessage.From = fromaddress.ToString();

                    gmessage.Domain = new MailAddress(fromaddress.Address).Host;


                    gmessage.To = String.Join(",", toList.ToArray());


                    if (!String.IsNullOrEmpty(gmessage.Domain))
                    {
                        gmessage.ClientId = new Global(_context).GetClientIdFromDomain(gmessage.Domain);

                        int ticketid = 0;

                        if (gmessage.ClientId > 0)
                        {
                            try
                            {

                                ClientTicket ticket = new ClientTicket();
                                ticket.ClientId = gmessage.ClientId;
                                ticket.IssueDate = gmessage.Date;
                                ticket.Name = gmessage.Subject;
                                ticketid = new Global(_context).TicketCreate(ticket);

                            }
                            catch
                            {
                            }

                            gmessage.ClientTicketId = ticketid;

                            ClientTicketNote note = new ClientTicketNote();
                            note.ClientTicketId = gmessage.ClientTicketId;
                            note.Date = gmessage.Date;
                            note.Note = gmessage.TextBody;
                            note.From = gmessage.From;
                            note.Summary = gmessage.Subject;
                            int noteid = new Global(_context).TicketNoteCreate(note);
                        }

                    }
                    //folder.AddFlags(uid, MessageFlags.Seen, true);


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

