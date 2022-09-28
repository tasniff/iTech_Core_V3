using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class ClientTicketStatus
    {
        public ClientTicketStatus()
        {
            Disabled = true;
            DateCreated = DateModified = DateTime.Now;
            Order = 999;
        }

        public int ClientTicketStatusId { get; set; }

        [Display(Name = "Client")]
        public int ClientId { get; set; }

        [Display(Name = "Disabled")]
        public bool Disabled { get; set; } = true;

        [Display(Name = "Default Closed")]
        public bool IsDefault { get; set; } = false;


        public int TicketStatusTypeId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Status")]
        public string Name { get; set; }

        [StringLength(255)]
        [Display(Name = "Notes")]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }

        public int Order { get; set; } = 999;

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Date Modified")]
        public DateTime DateModified { get; set; }

        public Client Client { get; set; }
        public TicketStatusType TicketStatusType { get; set; }

        public List<ClientTicket> ClientTickets { get; set; }

    }
}
