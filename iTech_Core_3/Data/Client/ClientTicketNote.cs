using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class ClientTicketNote
    {

        public ClientTicketNote()
        {
            Date = DateCreated = DateModified = DateTime.Now;
            PrivacyTypeId = 1;  // 1- Public, 2 - Private

        }

        public int ClientTicketNoteId { get; set; }

        [Display(Name = "Client")]
        public int ClientTicketId { get; set; }

        [StringLength(450)]
        [Display(Name = "Owner")]
        public string CreatorUserId { get; set; }

        [Display(Name = "Privacy")]
        public int PrivacyTypeId { get; set; }

        [StringLength(1000)]
        public string MessageId { get; set; }

        public DateTime Date { get; set; }

        [StringLength(400)]
        public string From { get; set; }

        [StringLength(4000)]
        public string To { get; set; }

        [StringLength(4000)]
        public string Cc { get; set; }

        [Required]
        [StringLength(1000)]
        public string Summary { get; set; }

        [Required]
        [Display(Name = "Note")]
        [DataType(DataType.MultilineText)]
        public string Note { get; set; }

        public string RawData { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Date Modified")]
        public DateTime DateModified { get; set; }

        public virtual ClientTicket ClientTicket { get; set; }

        public virtual ApplicationUser ApplicationUser { get; set; }

        public virtual PrivacyType PrivacyType { get; set; }


    }
}
