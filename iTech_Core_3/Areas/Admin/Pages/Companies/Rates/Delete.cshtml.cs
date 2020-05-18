using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies.Rates
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CompanyRate CompanyRate { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rCompanyRateId, int rCompanyId)
        {
            if (rCompanyRateId == null)
            {
                return NotFound();
            }

            CompanyRate = await _context.CompanyRates
                .Include(c => c.BillingType)
                .Include(c => c.Company).FirstOrDefaultAsync(m => m.CompanyRateId == rCompanyRateId);

            if (CompanyRate == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? rCompanyRateId, int rCompanyId)
        {
            if (rCompanyRateId == null)
            {
                return NotFound();
            }

            CompanyRate = await _context.CompanyRates.FindAsync(rCompanyRateId);

            if (CompanyRate != null)
            {
                _context.CompanyRates.Remove(CompanyRate);
                await _context.SaveChangesAsync();
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index", new { rCompanyId = CompanyRate.CompanyId });
        }
    }
}
