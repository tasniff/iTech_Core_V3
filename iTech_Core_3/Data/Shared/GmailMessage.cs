using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class GmailMessage
    {

        public string MessageId { get; set; }

        public DateTime Date { get; set; }


        public string Offset { get; set; }


        public string Domain { get; set; }

        public string From { get; set; }

        public string To { get; set; }

        public string ReplyTo { get; set; }

        public string Cc { get; set; }

        public string Folder { get; set; }

        public string Bcc { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public string HtmlBody { get; set; }
        public string TextBody { get; set; }

        public string Importance { get; set; }

        public string Priority { get; set; }
        public string XPriority { get; set; }

        public string Sender { get; set; }

        public string Headers { get; set; }

        public string MimeVersion { get; set; }

        public string References { get; set; }

        public string AddResult { get; set; }

        public int ClientId { get; set; } = 0;

        public int ClientTicketId { get; set; } = 0;

    }

}
