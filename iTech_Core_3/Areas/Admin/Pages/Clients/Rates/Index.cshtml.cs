using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;
using Org.BouncyCastle.Crypto.Engines;

namespace iTech
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientRate> ClientRate { get;set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        public async Task OnGetAsync()
        {
            ClientRate = await _context.ClientRates
                .Include(c => c.Client)
                .Include(c => c.CompanyRate)
                .Include(c => c.CompanyRate.BillingType)
                .Where(c => c.ClientId == rClientId)
                .OrderBy(c => c.Disabled)
                .ThenBy(c => c.Order)
                .ToListAsync();
        }
    }
}
