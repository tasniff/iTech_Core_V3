using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.BillingTypes
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            BillingType = await _context.BillingTypes.FindAsync(id);

            if (BillingType != null)
            {
                _context.BillingTypes.Remove(BillingType);
                await _context.SaveChangesAsync();
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index");
        }
    }
}
