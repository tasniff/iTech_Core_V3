using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices
{
    public class InvoiceTotalsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public InvoiceTotalsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientInvoiceTotal> ClientInvoiceTotals { get;set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }

        public async Task OnGetAsync()
        {
            ClientInvoiceTotals = await _context.ClientInvoiceTotals
                .Include(c => c.ClientInvoice)
                .Include(c => c.ClientRate)
                .Where(c => c.ClientInvoiceId == rClientInvoiceId)
                .ToListAsync();
        }
    }
}
