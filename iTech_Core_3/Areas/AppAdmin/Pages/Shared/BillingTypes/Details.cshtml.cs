using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.BillingTypes
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public BillingType BillingType { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rBillingTypeId)
        {
            if (rBillingTypeId == null)
            {
                return NotFound();
            }

            BillingType = await _context.BillingTypes.FirstOrDefaultAsync(m => m.BillingTypeId == rBillingTypeId);

            if (BillingType == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
