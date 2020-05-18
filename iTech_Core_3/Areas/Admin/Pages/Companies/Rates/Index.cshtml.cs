using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies.Rates
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CompanyRate> CompanyRate { get; set; }

        public async Task OnGetAsync(int rCompanyId)
        {
            CompanyRate = await _context.CompanyRates
                .Include(c => c.BillingType)
                .Include(c => c.Company)
                .Include(c => c.Company.CompanyRates)
                .OrderBy(c => c.Disabled)
                .ThenBy(c => c.BillingType.Name)
                .ThenBy(c => c.Name)
                .ThenBy(c => c.Amount)
                .ToListAsync();
        }
    }
}
