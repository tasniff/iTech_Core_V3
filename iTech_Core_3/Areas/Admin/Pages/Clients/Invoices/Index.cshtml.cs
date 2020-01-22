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
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientInvoice> ClientInvoice { get;set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        public async Task OnGetAsync()
        {
            ClientInvoice = await _context.ClientInvoices
                .Include(c => c.Client)
                .Include(c => c.ClientAddress)
                .ThenInclude(ca => ca.State)
                .Include(c => c.CompanyAddress)
                .ThenInclude(ca => ca.State)
                .Where(c => c.ClientId == rClientId)
                .OrderByDescending(c => c.EndDate)
                .ToListAsync();
        }
    }
}
