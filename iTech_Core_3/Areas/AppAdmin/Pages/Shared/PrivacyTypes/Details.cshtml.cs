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
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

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
    }
}
