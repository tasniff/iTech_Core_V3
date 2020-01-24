using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices.Works
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientInvoiceWork> ClientInvoiceWork { get;set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }

        public async Task OnGetAsync()
        {
            ClientInvoiceWork = await _context.ClientInvoiceWorks
                .Include(c => c.ClientInvoice)
                .Include(c => c.ClientTicketWork)
                .Include(c => c.ClientTicketWork.ClientTicket)
                .Include(c => c.ClientTicketWork.ClientRate)
                .Include(c => c.ClientTicketWork.ClientRate.CompanyRate)
                .Include(c => c.ClientTicketWork.ClientRate.CompanyRate.BillingType)
                .Where(c => c.ClientInvoiceId == rClientInvoiceId)
                .OrderBy(c => c.ClientTicketWork.DateWorkDone)
                .ToListAsync();
        }
    }
}
