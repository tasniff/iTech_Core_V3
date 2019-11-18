using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies.Addresses
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public CompanyAddress CompanyAddress { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rCompanyAddressId)
        {
            if (rCompanyAddressId == null)
            {
                return NotFound();
            }

            CompanyAddress = await _context.CompanyAddresses
                .Include(c => c.Company)
                .Include(c => c.State).FirstOrDefaultAsync(m => m.CompanyAddressId == rCompanyAddressId);

            if (CompanyAddress == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
