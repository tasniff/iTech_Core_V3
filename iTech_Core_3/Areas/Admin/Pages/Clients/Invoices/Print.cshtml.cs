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
    public class PrintModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public PrintModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ClientInvoice ClientInvoice { get; set; }

        public List<ClientInvoiceWork> ClientInvoiceWorks { get; set; }

        public List<ClientInvoiceTotal> ClientInvoiceTotals { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {

            ClientInvoice = await _context.ClientInvoices
                .Include(c => c.Client)
                .Include(cla => cla.ClientAddress)
                .Include(cla => cla.ClientAddress.State)
                .Include(coa => coa.CompanyAddress)
                .Include(coa => coa.CompanyAddress.Company)
                .Include(coa => coa.CompanyAddress.State)
                .FirstOrDefaultAsync(m => m.ClientInvoiceId == rClientInvoiceId);

            ClientInvoiceTotals = await _context.ClientInvoiceTotals
                .Include(c => c.ClientRate)
                .Where(m => m.ClientInvoiceId == rClientInvoiceId)
                .ToListAsync();

            ClientInvoiceWorks = await _context.ClientInvoiceWorks
                .Include(c => c.ClientTicketWork)
                .Include(c => c.ClientTicketWork.ClientTicket)
                .Include(c => c.ClientTicketWork.ClientRate)
                .Include(c => c.ClientTicketWork.ApplicationUser)
                .Where(m => m.ClientInvoiceId == rClientInvoiceId)
                .Where(m => m.ClientTicketWork.ClientRate.CompanyRate.BillingTypeId != 1)
                .ToListAsync();

            if (ClientInvoice == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
