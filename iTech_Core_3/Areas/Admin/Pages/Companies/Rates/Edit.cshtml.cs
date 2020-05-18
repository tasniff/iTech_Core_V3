using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies.Rates
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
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
            ViewData["BillingTypeId"] = new SelectList(_context.BillingTypes, "BillingTypeId", "Name");
            ViewData["CompanyId"] = new Global(_context).GetCompanySelectListByCompanyId(rCompanyId);
            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rCompanyRateId)
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(CompanyRate).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompanyRateExists(CompanyRate.CompanyRateId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index", new { rCompanyId = CompanyRate.CompanyId });
        }

        private bool CompanyRateExists(int id)
        {
            return _context.CompanyRates.Any(e => e.CompanyRateId == id);
        }
    }
}
