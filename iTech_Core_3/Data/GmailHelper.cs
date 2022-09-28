using iTech.Areas.Admin.Pages.Clients.Invoices;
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

        public int InboxCount = 0;
        public int SentCount = 0;

        public int SkippedCount = 0;
        public int NewTicketCount = 0;
        public int NewMessageCount = 0;

        public string DomainName;

        //public List<GmailMessage> SkippedAlreadyExisted = new List<GmailMessage>();

        //public List<GmailMessage> NewTickets = new List<GmailMessage>();

        //public List<GmailMessage> NewMessages = new List<GmailMessage>();

        //public List<GmailMessage> SkippedNotClient = new List<GmailMessage>();

        //public List<GmailMessage> SkippedError = new List<GmailMessage>();

        public List<GmailMessage> ProcessList = new List<GmailMessage>();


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

        public bool FullProcess()
        {
            ProcessList.AddRange(ProcessFolder(GmailFolderTypes.Inbox));
            ProcessList.AddRange(ProcessFolder(GmailFolderTypes.Sent));

            ProcessMessages(ProcessList);

            return true;
        }


        public List<GmailMessage> ProcessFolder(GmailFolderTypes foldertype)
        {
            List<GmailMessage> messages = new List<GmailMessage>();


            using (var client = new ImapClient())
            {
                client.ServerCertificateValidationCallback = (s, c, ch, e) => true;
                client.Connect("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
                //client.Authenticate("support@ubidog.com", "nutvefacdwtfrwsx");
                client.Authenticate("support@ubidog.com", "lkwggqkqujbppkiv");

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


                var uids = folder.Search(SearchQuery.DeliveredAfter(DaysToCheck.Date));

                var items = folder.Fetch(uids, MessageSummaryItems.InternalDate | MessageSummaryItems.Flags);

                foreach (var item in items)
                {

                    var message = folder.GetMessage(item.UniqueId);

                    var gmessage = new GmailMessage
                    {
                        MessageId = message.MessageId,
                        //Date = message.Date.DateTime.AddHours(-8),
                        Subject = message.Subject
                    };

                    if (foldertype == GmailFolderTypes.Inbox)
                    {
                        InboxCount++;
                        gmessage.Folder = "Inbox";
                        gmessage.Date = item.InternalDate.Value.UtcDateTime.AddHours(-7);
                    }
                    else
                    {
                        SentCount++;
                        gmessage.Folder = "Sent";
                        gmessage.Date = message.Date.UtcDateTime.AddHours(-7);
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

                    if (ubidogEmailList.Contains(fromaddress.Address))
                    {
                        gmessage.Domain = new MailAddress(toaddress.Address).Host;
                    }
                    else
                    {
                        gmessage.Domain = new MailAddress(fromaddress.Address).Host;
                    }

                    if (DomainName != null)
                    {
                        if (gmessage.Domain != DomainName) continue;
                    }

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


                    //gmessage.Body = message.Body.ToString();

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
                    if (message.MimeVersion != null) gmessage.MimeVersion = message.MimeVersion.ToString();

                    messages.Add(gmessage);
                }
                client.Disconnect(true);
            }
            return messages;
        }


        public bool ProcessMessages(List<GmailMessage> messages)
        {
            ClientTicketEmailRepo emailRepo = new ClientTicketEmailRepo(_context);
            ClientRepo clientRepo = new ClientRepo(_context);

            foreach (var message in messages.OrderBy(m => m.Date))
            {
                // Check if message exists.  If so, mark read and move on.
                // ------------------------------------------------------
                if (emailRepo.CheckEmailExists(message.MessageId))
                {
                    message.AddResult = "Skipped - Message Already Exists";
                    SkippedCount++;
                    continue;
                }
                // ------------------------------------------------------


                int clientId = 0;
                int ticketId = 0;
                int noteId = 0;

                // Check Existing Notes for References
                // ------------------------------------------------------
                ticketId = emailRepo.CheckReferences(message.References);
                // ------------------------------------------------------

                #region Add to ticket if references match existing note
                if (ticketId > 0)
                {
                    message.ClientTicketId = ticketId;

                    if (CreateTicket)
                    {
                        try
                        {
                            ClientTicketEmail email = new ClientTicketEmail();

                            email.ClientTicketId = ticketId;
                            email.MessageId = message.MessageId;
                            email.Date = message.Date;
                            email.From = message.From;
                            email.To = message.To;
                            email.Cc = message.Cc;
                            email.Subject = message.Subject;
                            email.Priority = message.Priority;
                            email.XPriority = message.XPriority;
                            email.Importance = message.Importance;
                            email.ReplyTo = message.ReplyTo;
                            email.HtmlBody = message.HtmlBody;
                            email.TextBody = message.TextBody;
                            email.References = message.References;
                            email.Headers = message.Headers;
                            email.Sender = message.Sender;
                            email.MimeVersion = message.MimeVersion;

                            noteId = emailRepo.AddEmail(email);

                            message.AddResult = "Added New - Existing Ticket";
                            NewMessageCount++;
                        }
                        catch
                        {
                            message.AddResult = "Existing Not Added - Catch While Adding";
                            SkippedCount++;
                        }

                    }
                    else
                    {
                        message.AddResult = "Existing Not Added - Preview";
                        NewMessageCount++;
                        //NewMessages.Add(message);
                    }

                    continue;

                }
                #endregion

                #region Skip due to cannot determine domain
                if (String.IsNullOrEmpty(message.Domain))
                {
                    message.AddResult = "Skipped - Could Not Determine Domain";
                    SkippedCount++;
                    continue;
                }
                #endregion


                #region Check if client
                clientId = clientRepo.GetClientIdFromDomain(message.Domain);
                #endregion

                #region Skipped due to not a client
                if (clientId == 0)
                {
                    message.AddResult = "Skipped - Not A Client";
                    SkippedCount++;
                    continue;
                }
                #endregion

                message.ClientId = clientId;

                if (CreateTicket)
                {
                    ClientTicketRepo ticketdal = new ClientTicketRepo(_context);

                    ClientTicket ticket = new ClientTicket();
                    ticket.ClientId = message.ClientId;
                    ticket.IssueDate = message.Date;
                    ticket.Name = message.Subject;

                    ticketId = ticketdal.AddTicket(ticket);

                    if (ticketId > 0)
                    {

                        message.ClientTicketId = ticketId;

                        ClientTicketEmail email = new ClientTicketEmail();

                        email.ClientTicketId = ticketId;
                        email.MessageId = message.MessageId;
                        email.Date = message.Date;
                        email.From = message.From;
                        email.To = message.To;
                        email.Cc = message.Cc;
                        email.Subject = message.Subject;
                        email.Priority = message.Priority;
                        email.XPriority = message.XPriority;
                        email.Importance = message.Importance;
                        email.ReplyTo = message.ReplyTo;
                        email.HtmlBody = message.HtmlBody;
                        email.TextBody = message.TextBody;
                        email.References = message.References;
                        email.Headers = message.Headers.ToString();
                        email.Sender = message.Sender;
                        email.MimeVersion = message.MimeVersion;
                        email.Domain = message.Domain;

                        noteId = emailRepo.AddEmail(email);

                        message.AddResult = "Added New - New Ticket";
                        NewTicketCount++;
                    }
                }
                else
                {
                    message.AddResult = "New Not Added - Create Flag False";
                    NewTicketCount++;
                }

            }

            return true;
        }


        //public int ReadMailBox(GmailFolderTypes foldertype)
        //{
        //    int count = 0;

        //    using (var client = new ImapClient())
        //    {
        //        client.ServerCertificateValidationCallback = (s, c, ch, e) => true;
        //        client.Connect("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
        //        client.Authenticate("support@ubidog.com", "lihzmozyaupmqzsi");

        //        //mailclient.Connect("imap.gmail.com", 993, true);
        //        //var oauth2 = new SaslMechanismOAuth2("support@ubidog.com", credential.Token.AccessToken);
        //        //mailclient.Authenticate(oauth2);


        //        IMailFolder folder = null;

        //        if (foldertype == GmailFolderTypes.Inbox)
        //        {
        //            folder = client.Inbox;
        //        }
        //        else
        //        {
        //            folder = client.GetFolder(MailKit.SpecialFolder.Sent);
        //        }

        //        folder.Open(FolderAccess.ReadOnly);


        //        //var uids = folder.Search(SearchQuery.NotSeen);
        //        var uids = folder.Search(SearchQuery.DeliveredAfter(DaysToCheck.Date));


        //        foreach (var uid in uids)
        //        {
        //            count++;

        //            ClientTicketEmailRepo emaildal = new ClientTicketEmailRepo(_context);
        //            ClientRepo clientdal = new ClientRepo(_context);


        //            var message = folder.GetMessage(uid);

        //            var gmessage = new GmailMessage
        //            {
        //                MessageId = message.MessageId
        //            };

        //            var attachments = message.Attachments.ToList();

        //            if (attachments.Any())
        //            {
        //                // Only multipart mails can have attachments
        //                var multipart = message.Body as Multipart;
        //                if (multipart != null)
        //                {
        //                    foreach (var attachment in attachments)
        //                    {
        //                        multipart.Remove(attachment);
        //                    }
        //                }
        //                message.Body = multipart;
        //            }


        //            //gmessage.Body = message.Body.ToString();

        //            if (foldertype == GmailFolderTypes.Inbox)
        //            {
        //                gmessage.Date = message.Date.Date;
        //                //gmessage.Date = message.Date.DateTime.AddHours(-8);
        //                gmessage.Offset = message.Date.Offset.ToString();
        //                gmessage.Folder = "Inbox";
        //            }
        //            else
        //            {
        //                gmessage.Date = message.Date.Date;
        //                gmessage.Offset = message.Date.Offset.ToString();
        //                gmessage.Folder = "Sent";
        //            }


        //            MailboxAddress fromaddress = null;
        //            foreach (var a in message.From.Mailboxes)
        //            {
        //                fromaddress = a;
        //                break;
        //            }

        //            MailboxAddress toaddress = null;
        //            foreach (var a in message.To.Mailboxes)
        //            {
        //                toaddress = a;
        //                break;
        //            }


        //            gmessage.Body = message.Body.ToString();

        //            if (String.IsNullOrWhiteSpace(message.Subject))
        //            {
        //                gmessage.Subject = "[--- SUBJECT EMPTY ---]";
        //            }
        //            else
        //            {
        //                gmessage.Subject = message.Subject;
        //            }



        //            if (String.IsNullOrWhiteSpace(message.TextBody))
        //            {
        //                gmessage.TextBody = "[--- MESSAGE BODY EMPTY ---]";
        //            }
        //            else
        //            {
        //                gmessage.TextBody = message.TextBody;
        //            }



        //            if (message.HtmlBody != null)
        //            {
        //                gmessage.HtmlBody = System.Net.WebUtility.HtmlEncode(gmessage.HtmlBody);
        //            }


        //            if (ubidogEmailList.Contains(fromaddress.Address))
        //            {
        //                gmessage.Domain = new MailAddress(toaddress.Address).Host;
        //            }
        //            else
        //            {
        //                gmessage.Domain = new MailAddress(fromaddress.Address).Host;
        //            }

        //            gmessage.From = String.Join(",", message.From.Mailboxes.ToArray().Distinct());

        //            gmessage.To = String.Join(",", message.To.Mailboxes.ToArray().Distinct());

        //            gmessage.Cc = String.Join(",", message.Cc.Mailboxes.ToArray().Distinct());

        //            gmessage.ReplyTo = String.Join(",", message.ReplyTo.Mailboxes.ToArray().Distinct());

        //            gmessage.References = String.Join(",", message.References.ToArray());

        //            gmessage.XPriority = message.XPriority.ToString();
        //            gmessage.Priority = message.Priority.ToString();
        //            gmessage.Importance = message.Importance.ToString();
        //            gmessage.Headers = message.Headers.ToString();
        //            gmessage.Sender = message.Sender != null ? message.Sender.ToString() : String.Empty;
        //            gmessage.MimeVersion = message.MimeVersion.ToString();

        //            // Check if message exists.  If so, mark read and move on.
        //            // ------------------------------------------------------
        //            if (emaildal.CheckEmailExists(message.MessageId))
        //            {
        //                gmessage.AddResult = "Skipped - Message Already Exists";
        //                SkippedAlreadyExisted.Add(gmessage);

        //                //folder.AddFlags(uid, MessageFlags.Seen, true);
        //                continue;
        //            }
        //            // ------------------------------------------------------


        //            int clientId = 0;
        //            int ticketId = 0;
        //            int noteId = 0;

        //            // Check Existing Notes for References
        //            // ------------------------------------------------------
        //            ticketId = emaildal.CheckReferences(message.References.ToList());
        //            // ------------------------------------------------------

        //            #region Add to ticket if references match existing note
        //            if (ticketId > 0)
        //            {
        //                gmessage.ClientTicketId = ticketId;

        //                if (CreateTicket)
        //                {
        //                    try
        //                    {
        //                        ClientTicketEmail email = new ClientTicketEmail();

        //                        email.ClientTicketId = ticketId;
        //                        email.MessageId = gmessage.MessageId;
        //                        email.Date = gmessage.Date;
        //                        email.From = gmessage.From;
        //                        email.To = gmessage.To;
        //                        email.Cc = gmessage.Cc;
        //                        email.Subject = gmessage.Subject;
        //                        email.Body = gmessage.Body;
        //                        email.Priority = gmessage.Priority;
        //                        email.XPriority = gmessage.XPriority;
        //                        email.Importance = gmessage.Importance;
        //                        email.ReplyTo = gmessage.ReplyTo;
        //                        email.Body = gmessage.Body;
        //                        email.HtmlBody = gmessage.HtmlBody;
        //                        email.TextBody = gmessage.TextBody;
        //                        email.References = gmessage.References;
        //                        email.Headers = gmessage.Headers;
        //                        email.Sender = gmessage.Sender;
        //                        email.MimeVersion = gmessage.MimeVersion;

        //                        noteId = emaildal.AddEmail(email);

        //                        gmessage.AddResult = "Added New - Existing Ticket";
        //                        NewMessages.Add(gmessage);
        //                        //folder.AddFlags(uid, MessageFlags.Seen, true);

        //                    }
        //                    catch
        //                    {
        //                        gmessage.AddResult = "Existing Not Added - Catch While Adding";
        //                        SkippedError.Add(gmessage);
        //                    }

        //                }
        //                else
        //                {
        //                    gmessage.AddResult = "Existing Not Added - Preview";
        //                    NewMessages.Add(gmessage);
        //                }

        //                continue;

        //            }
        //            #endregion

        //            #region Skip due to cannot determine domain
        //            if (String.IsNullOrEmpty(gmessage.Domain))
        //            {
        //                gmessage.AddResult = "Skipped - Could Not Determine Domain";
        //                SkippedError.Add(gmessage);
        //                continue;
        //            }
        //            #endregion


        //            #region Check if client
        //            clientId = clientdal.GetClientIdFromDomain(gmessage.Domain);
        //            #endregion

        //            #region Skipped due to not a client
        //            if (clientId == 0)
        //            {
        //                gmessage.AddResult = "Skipped - Not A Client";
        //                SkippedNotClient.Add(gmessage);
        //                continue;
        //            }
        //            #endregion

        //            gmessage.ClientId = clientId;

        //            if (CreateTicket)
        //            {
        //                ClientTicketRepo ticketdal = new ClientTicketRepo(_context);

        //                ClientTicket ticket = new ClientTicket();
        //                ticket.ClientId = gmessage.ClientId;
        //                ticket.IssueDate = gmessage.Date;
        //                ticket.Name = gmessage.Subject;

        //                ticketId = ticketdal.AddTicket(ticket);

        //                if (ticketId > 0)
        //                {

        //                    gmessage.ClientTicketId = ticketId;

        //                    ClientTicketEmail email = new ClientTicketEmail();

        //                    email.ClientTicketId = ticketId;
        //                    email.MessageId = gmessage.MessageId;
        //                    email.Date = gmessage.Date;
        //                    email.From = gmessage.From;
        //                    email.To = gmessage.To;
        //                    email.Cc = gmessage.Cc;
        //                    email.Subject = gmessage.Subject;
        //                    email.Body = gmessage.Body;
        //                    email.Priority = gmessage.Priority;
        //                    email.XPriority = gmessage.XPriority;
        //                    email.Importance = gmessage.Importance;
        //                    email.ReplyTo = gmessage.ReplyTo;
        //                    email.Body = gmessage.Body;
        //                    email.HtmlBody = gmessage.HtmlBody;
        //                    email.TextBody = gmessage.TextBody;
        //                    email.References = gmessage.References;
        //                    email.Headers = gmessage.Headers;
        //                    email.Sender = gmessage.Sender;
        //                    email.MimeVersion = gmessage.MimeVersion;

        //                    noteId = emaildal.AddEmail(email);

        //                    gmessage.AddResult = "Added New - New Ticket";

        //                    NewTickets.Add(gmessage);

        //                    //folder.AddFlags(uid, MessageFlags.Seen, true);
        //                }
        //            }
        //            else
        //            {
        //                gmessage.AddResult = "New Not Added - Create Flag False";
        //                NewTickets.Add(gmessage);
        //            }

        //        }

        //        client.Disconnect(true);
        //    }

        //    return count;
        //}

    }

    public enum GmailFolderTypes
    {
        Inbox,
        Sent
    }


    public class EmailProcessItem
    {
        public string Uid { get; set; }

        public DateTime Date { get; set; }


    }

}