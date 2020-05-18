using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientInvoice
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ClientInvoice()
        {
            Disabled = false;
            Date = DateCreated = DateModified = DateTime.Now;
            StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            EndDate = StartDate.AddMonths(1).AddDays(-1);
            Billed = false;
            Locked = false;

        }

        public int ClientInvoiceId { get; set; }

        public bool Disabled { get; set; }

        public bool Billed { get; set; }

        public bool Locked { get; set; }

        public int ClientId { get; set; }

        [Display(Name = "Invoice Date")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Invoice Name")]
        public string Name { get; set; }

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public int ClientAddressId { get; set; }

        public int CompanyAddressId { get; set; }

        [Display(Name = "Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        public DateTime DateModified { get; set; }

        public Client Client { get; set; }

        [Display(Name = "Client Address")]
        public ClientAddress ClientAddress { get; set; }

        [Display(Name = "Company Address")]
        public CompanyAddress CompanyAddress { get; set; }

        public List<ClientInvoiceWork> ClientInvoiceWorks { get; set; }

        public List<ClientInvoiceTotal> ClientInvoiceTotals { get; set; }





    }
}
