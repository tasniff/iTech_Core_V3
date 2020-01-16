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

        [DataType(DataType.Date)]
        [Display(Name = "Issue Date")]
        public DateTime IssueDate { get; set; }

        [Required]
        [StringLength(78)]
        [Display(Name = "Ticket")]
        public string Name { get; set; }

        [Display(Name = "Note")]
        [DataType(DataType.MultilineText)]
        public string Note { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Date Closed")]
        public DateTime? DateClosed { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Date Modified")]
        public DateTime DateModified { get; set; }

        public string CreatorUserId { get; set; }

        public virtual Client Client { get; set; }

        [StringLength(450)]
        [Display(Name = "Owner")]
        public virtual ApplicationUser Owner { get; set; }

        public virtual ClientTicketStatus ClientTicketStatus { get; set; }

        public List<ClientTicketWork> ClientTicketWorks { get; set; }

        public List<ClientTicketNote> ClientTicketNotes { get; set; }

    }
}
