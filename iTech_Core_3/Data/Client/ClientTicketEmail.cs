using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class ClientTicketEmail
    {

        public ClientTicketEmail()
        {
            Date = DateCreated = DateModified = DateTime.Now;
            PrivacyTypeId = 1;  // 1- Public, 2 - Private
            Archived = false;

        }

        public int ClientTicketEmailId { get; set; }


        public bool Archived { get; set; }

        [Display(Name = "Client")]
        public int ClientTicketId { get; set; }

        [Display(Name = "Privacy")]
        public int PrivacyTypeId { get; set; }

        [StringLength(1000)]
        public string MessageId { get; set; }

        public DateTime Date { get; set; }

        [StringLength(1000)]
        public string Sender { get; set; }

        [StringLength(255)]
        public string Domain { get; set; }


        [StringLength(1000)]
        public string From { get; set; }

        [StringLength(4000)]
        public string To { get; set; }

        [StringLength(4000)]
        public string Cc { get; set; }

        [StringLength(4000)]
        public string ReplyTo { get; set; }


        [StringLength(255)]
        public string MimeVersion { get; set; }


        [StringLength(1000)]
        public string Subject { get; set; }

        public string HtmlBody { get; set; }
        public string TextBody { get; set; }


        [DataType(DataType.MultilineText)]
        public string Headers { get; set; }


        [DataType(DataType.MultilineText)]
        public string References { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Date Modified")]
        public DateTime DateModified { get; set; }

        [StringLength(255)]
        public string XPriority { get; set; }

        [StringLength(255)]
        public string Priority { get; set; }

        [StringLength(255)]
        public string Importance { get; set; }

        public ClientTicket ClientTicket { get; set; }

        public PrivacyType PrivacyType { get; set; }


    }
}
