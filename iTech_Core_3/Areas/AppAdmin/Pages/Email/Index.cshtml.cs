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

namespace iTech.Areas.AppAdmin.Pages.Email
{
    public class IndexModel : PageModel
    {
        //private readonly iTech.Data.ApplicationDbContext _context;
        public async void OnGet()
        {
            UserCredential credential;
            string[] scopes = new string[] { "https://mail.google.com/" }; // user basic profile

            //Read client id and client secret from Web config file

            credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                new ClientSecrets
                {
                    ClientId = "323670879772-n1dnum1e61ecoermb607ieg2fdbsri1n.apps.googleusercontent.com",
                    ClientSecret = "kMLghspECUWlm0N-G7N2L_J5"
                },
                scopes,
                "user",
                CancellationToken.None,
                //new FileDataStore("Auth.Api.Store")
                null
            );

            using (var client = new ImapClient())
            {
                List<GmailMessage> messages = new List<GmailMessage>();
                List<string> toList = new List<string>();
                List<string> fromList = new List<string>();

                client.Connect("imap.gmail.com", 993, true);

                var oauth2 = new SaslMechanismOAuth2("support@ubidog.com", credential.Token.AccessToken);
                client.Authenticate(oauth2);

                client.Inbox.Open(FolderAccess.ReadOnly);

                var folder = client.Inbox;

                var uids = folder.Search(SearchQuery.NotSeen);

                foreach (var uid in uids)
                {
                    var message = client.Inbox.GetMessage(uid);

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
                        gmessage.From = a.ToString();
                        break;
                    }

                    foreach (var a in message.To.Mailboxes)
                    {
                        if (!toList.Contains(a.ToString())) toList.Add(a.ToString());
                    }

                    gmessage.To = String.Join(",", toList.ToArray());


                    //folder.AddFlags(uid, MessageFlags.Seen, true);


                    this.Messages.Add(gmessage);



                    // write the message to a file
                    //message.WriteTo(string.Format("{0}.eml", uid));
                }

                client.Disconnect(true);
            }
        }

        public List<GmailMessage> Messages { get; set; } = new List<GmailMessage>();

    }
}

