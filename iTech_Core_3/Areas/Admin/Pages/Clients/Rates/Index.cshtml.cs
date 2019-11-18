using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Rates
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientRate> ClientRate { get; set; }

        public async Task OnGetAsync(int rCompanyId, int rClientId)
        {
            ClientRate = await _context.ClientRates
                .Include(c => c.Client)
                .Include(c => c.CompanyRate)
                .Include(c => c.CompanyRate.BillingType)
                .Where(c => c.ClientId == rClientId)
                .OrderBy(c => c.Disabled)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }
    }
}
