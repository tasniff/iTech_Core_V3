using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class ClientTicket
    {

        public ClientTicket()
        {
            DateCreated = DateModified = DateTime.Now;
            IssueDate = DateTime.Now;
            ClientTicketStatusId = 1;

        }

        public int ClientTicketId { get; set; }

        [Display(Name = "Client")]
        public int ClientId { get; set; }

        [Display(Name = "Status")]
        public int ClientTicketStatusId { get; set; }

        [Display(Name = "Issue Date")]
        [DataType(DataType.DateTime)]
        public DateTime IssueDate { get; set; }

        [Required]
        [StringLength(1000)]
        [Display(Name = "Ticket")]
        public string Name { get; set; }

        [Display(Name = "Note")]
        [DataType(DataType.MultilineText)]
        public string Note { get; set; }

        [Display(Name = "Date Closed")]
        [DataType(DataType.DateTime)]
        public DateTime? DateClosed { get; set; }

        [Display(Name = "Date Created")]
        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Date Modified")]
        [DataType(DataType.DateTime)]
        public DateTime DateModified { get; set; }

        public string CreatorUserId { get; set; }

        public virtual Client Client { get; set; }

        [StringLength(450)]
        [Display(Name = "Owner")]
        public virtual ApplicationUser Owner { get; set; }

        [Display(Name = "Status")]
        public virtual ClientTicketStatus ClientTicketStatus { get; set; }

        public virtual List<ClientTicketWork> ClientTicketWorks { get; set; }

        public virtual List<ClientTicketEmail> ClientTicketEmails { get; set; }

    }
}
