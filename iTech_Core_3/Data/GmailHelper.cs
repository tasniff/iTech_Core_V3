using iTech.Data;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace iTech.Helpers.Mail.Gmail
{
    public class GmailHelper
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DateTime DaysToCheck { get; set; } = DateTime.Now.AddDays(-7);

        public bool CreateTicket = false;

        public List<GmailMessage> SkippedAlreadyExisted = new List<GmailMessage>();

        public List<GmailMessage> NewTickets = new List<GmailMessage>();

        public List<GmailMessage> NewMessages = new List<GmailMessage>();

        public List<GmailMessage> SkippedNotClient = new List<GmailMessage>();

        public List<GmailMessage> SkippedError = new List<GmailMessage>();



        private readonly List<string> ubidogEmailList = new List<string>
                    {
                        "tsniff@ubidog.com",
                        "jharrison@ubidog.com",
                        "support@ubidog.com",
                        "troy.sniff@gmail.com"

                    };
        public GmailHelper(ApplicationDbContext context)
        {
            _context = context;
        }


        public int ReadMailBox(GmailFolderTypes foldertype)
        {
            int count = 0;

            using (var client = new ImapClient())
            {
                client.ServerCertificateValidationCallback = (s, c, ch, e) => true;
                client.Connect("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
                client.Authenticate("support@ubidog.com", "lihzmozyaupmqzsi");

                //mailclient.Connect("imap.gmail.com", 993, true);
                //var oauth2 = new SaslMechanismOAuth2("support@ubidog.com", credential.Token.AccessToken);
                //mailclient.Authenticate(oauth2);


                IMailFolder folder = null;

                if (foldertype == GmailFolderTypes.Inbox)
                {
                    folder = client.Inbox;
                }
                else
                {
                    folder = client.GetFolder(MailKit.SpecialFolder.Sent);
                }

                folder.Open(FolderAccess.ReadOnly);


                //var uids = folder.Search(SearchQuery.NotSeen);
                var uids = folder.Search(SearchQuery.DeliveredAfter(DaysToCheck.Date));


                foreach (var uid in uids)
                {
                    count++;

                    ClientTicketEmailRepo emaildal = new ClientTicketEmailRepo(_context);
                    ClientRepo clientdal = new ClientRepo(_context);


                    var message = folder.GetMessage(uid);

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

                    MailboxAddress fromaddress = null;
                    foreach (var a in message.From.Mailboxes)
                    {
                        fromaddress = a;
                        break;
                    }

                    MailboxAddress toaddress = null;
                    foreach (var a in message.To.Mailboxes)
                    {
                        toaddress = a;
                        break;
                    }


                    gmessage.Body = message.Body.ToString();

                    if (String.IsNullOrWhiteSpace(message.Subject))
                    {
                        gmessage.Subject = "[--- SUBJECT EMPTY ---]";
                    }
                    else
                    {
                        gmessage.Subject = message.Subject;
                    }



                    if (String.IsNullOrWhiteSpace(message.TextBody))
                    {
                        gmessage.HtmlBody = message.HtmlBody;
                        gmessage.TextBody = "[--- MESSAGE BODY EMPTY ---]";
                    }
                    else
                    {
                        gmessage.TextBody = message.TextBody;
                    }


                    //if (message.HtmlBody != null)
                    //{
                    //    gmessage.HtmlBody = System.Net.WebUtility.HtmlEncode(gmessage.HtmlBody);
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
                        SkippedAlreadyExisted.Add(gmessage);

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

                        if (CreateTicket)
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
                                NewMessages.Add(gmessage);
                                //folder.AddFlags(uid, MessageFlags.Seen, true);

                            }
                            catch
                            {
                                gmessage.AddResult = "Existing Not Added - Catch While Adding";
                                SkippedError.Add(gmessage);
                            }

                        }
                        else
                        {
                            gmessage.AddResult = "Existing Not Added - Preview";
                            NewMessages.Add(gmessage);
                        }

                        continue;

                    }
                    #endregion

                    #region Skip due to cannot determine domain
                    if (String.IsNullOrEmpty(gmessage.Domain))
                    {
                        gmessage.AddResult = "Skipped - Could Not Determine Domain";
                        SkippedError.Add(gmessage);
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
                        SkippedNotClient.Add(gmessage);
                        continue;
                    }
                    #endregion

                    gmessage.ClientId = clientId;

                    if (CreateTicket)
                    {
                        ClientTicketRepo ticketdal = new ClientTicketRepo(_context);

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

                            NewTickets.Add(gmessage);

                            //folder.AddFlags(uid, MessageFlags.Seen, true);
                        }
                    }
                    else
                    {
                        gmessage.AddResult = "New Not Added - Create Flag False";
                        NewTickets.Add(gmessage);
                    }

                }

                client.Disconnect(true);
            }

            return count;
        }

    }

    public enum GmailFolderTypes
    {
        Inbox,
        Sent
    }

}