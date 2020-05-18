using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientInvoiceWork
    {
        public ClientInvoiceWork()
        {
            DateAdded = DateTime.Now;
        }

        public int ClientInvoiceWorkId { get; set; }

        public int ClientInvoiceId { get; set; }

        public int ClientTicketWorkId { get; set; }

        [Display(Name = "Invoice")]
        public ClientInvoice ClientInvoice { get; set; }

        [Display(Name = "Details")]
        public virtual ClientTicketWork ClientTicketWork { get; set; }

        [Display(Name = "Date Generated")]
        public DateTime DateAdded { get; set; }

    }
}
