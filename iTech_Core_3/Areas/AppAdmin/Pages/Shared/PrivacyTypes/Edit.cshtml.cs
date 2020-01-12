using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.PrivacyTypes
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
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

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(PrivacyType).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PrivacyTypeExists(PrivacyType.PrivacyTypeId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index");
        }

        private bool PrivacyTypeExists(int id)
        {
            return _context.PrivacyTypes.Any(e => e.PrivacyTypeId == id);
        }
    }
}
