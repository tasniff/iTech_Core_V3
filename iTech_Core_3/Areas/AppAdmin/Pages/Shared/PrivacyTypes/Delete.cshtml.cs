using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.PrivacyTypes
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PrivacyType PrivacyType { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rPrivacyTypeId)
        {
            if (rPrivacyTypeId == null)
            {
                return NotFound();
            }

            PrivacyType = await _context.PrivacyTypes.FirstOrDefaultAsync(m => m.PrivacyTypeId == rPrivacyTypeId);

            if (PrivacyType == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? rPrivacyTypeId)
        {
            if (rPrivacyTypeId == null)
            {
                return NotFound();
            }

            PrivacyType = await _context.PrivacyTypes.FindAsync(rPrivacyTypeId);

            if (PrivacyType != null)
            {
                _context.PrivacyTypes.Remove(PrivacyType);
                await _context.SaveChangesAsync();
            }
        
            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index");
        }
    }
}
