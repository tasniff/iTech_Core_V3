using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace iTech.Data
{
    public class Client
    {

        public Client()
        {
            DateCreated = DateModified = DateTime.Now;
            Disabled = true;
        }

        public int ClientId { get; set; }

        [Display(Name = "Company")]
        public int CompanyId { get; set; } = 1;

        [Display(Name = "Disabled")]
        public bool Disabled { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Client")]
        public string Name { get; set; }

        [Display(Name = "Notes")]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }

        [Display(Name = "Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        public DateTime DateModified { get; set; }

        public Company Company { get; set; }

        public List<ClientAddress> ClientAddresses { get; set; }

        public List<ClientRate> ClientRates { get; set; }

        public List<ClientTicketStatus> ClientTicketStatuses { get; set; }

        public List<ClientTicket> ClientTickets { get; set; }

        public List<ClientDomain> ClientDomains { get; set; }

        public List<ClientInvoice> ClientInvoices { get; set; }
    }



}
