using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Company Company { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rCompanyId)
        {
            if (rCompanyId == null)
            {
                return NotFound();
            }

            Company = await _context.Companies
                .Include(c => c.ApplicationUser).FirstOrDefaultAsync(m => m.CompanyId == rCompanyId);

            if (Company == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? rCompanyId)
        {
            if (rCompanyId == null)
            {
                return NotFound();
            }

            Company = await _context.Companies.FindAsync(rCompanyId);

            if (Company != null)
            {
                _context.Companies.Remove(Company);
                await _context.SaveChangesAsync();
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index");
        }
    }
}
