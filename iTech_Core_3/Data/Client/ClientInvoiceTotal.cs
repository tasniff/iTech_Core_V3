using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientInvoiceTotal
    {
        public ClientInvoiceTotal()
        {
            NoCharge = false;
        }

        [Key]
        [Column(Order = 0)]
        public int ClientInvoiceId { get; set; }

        [Key]
        [Column(Order = 1)]
        public int ClientRateId { get; set; }

        [Required]
        [StringLength(250)]
        public string ClientRateName { get; set; }

        public int CompanyRateId { get; set; }

        [Required]
        [StringLength(250)]
        public string CompanyRateName { get; set; }

        public decimal Quantity { get; set; }

        [DataType(DataType.Currency)]
        public decimal CompanyRate { get; set; }

        public decimal Total { get; set; }

        public bool NoCharge { get; set; }

        public DateTime DateGenerated { get; set; }

        public ClientInvoice ClientInvoice { get; set; }

        public ClientRate ClientRate { get; set; }
    }
}
