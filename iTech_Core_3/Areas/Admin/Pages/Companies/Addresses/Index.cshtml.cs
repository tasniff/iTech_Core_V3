using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies.Addresses
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CompanyAddress> CompanyAddress { get; set; }

        public async Task OnGetAsync()
        {
            CompanyAddress = await _context.CompanyAddresses
                .Include(c => c.Company)
                .Include(c => c.State)
                .ToListAsync();
        }
    }
}
