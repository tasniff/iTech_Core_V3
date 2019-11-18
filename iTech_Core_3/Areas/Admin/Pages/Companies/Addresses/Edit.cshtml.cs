using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies.Addresses
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CompanyAddress CompanyAddress { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rCompanyAddressId, int rCompanyId)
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
            ViewData["CompanyId"] = new SelectList(_context.Companies.Where(c => c.CompanyId == rCompanyId), "CompanyId", "Name");
            ViewData["StateId"] = new SelectList(_context.States, "StateId", "AlphaCode");
            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(CompanyAddress).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CompanyAddressExists(CompanyAddress.CompanyAddressId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index", new { rCompanyId = CompanyAddress.CompanyId });
        }

        private bool CompanyAddressExists(int id)
        {
            return _context.CompanyAddresses.Any(e => e.CompanyAddressId == id);
        }
    }
}
