using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class ClientRate
    {

        public ClientRate()
        {
            DateCreated = DateModified = DateTime.Now;
            Disabled = true;
            NoCharge = false;
        }

        [Display(Name = "Client Rate Id")]
        public int ClientRateId { get; set; }

        [Display(Name = "Client Id")]
        public int ClientId { get; set; }

        [Display(Name = "Company Rate Id")]
        public int CompanyRateId { get; set; }

        public bool Disabled { get; set; }

        public bool NoCharge { get; set; }

        [Required]
        [StringLength(250)]
        [Display(Name = "Friendly Name")]
        public string Name { get; set; }

        public int Order { get; set; } = 999;

        [Display(Name = "Created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [Display(Name = "Modified")]
        public DateTime DateModified { get; set; } = DateTime.Now;

        [Display(Name = "Client")]
        public Client Client { get; set; }

        [Display(Name = "Company Rate")]
        public CompanyRate CompanyRate { get; set; }

        public List<ClientTicketWork> ClientTicketWorks { get; set; }

        public List<ClientInvoiceTotal> ClientInvoiceTotals { get; set; }





    }
}
