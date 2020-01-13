using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientRate ClientRate { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? rClientRateId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (rClientRateId == null)
            {
                return NotFound();
            }

            ClientRate = await _context.ClientRates
                .Include(c => c.Client)
                .Include(c => c.CompanyRate).FirstOrDefaultAsync(m => m.ClientRateId == rClientRateId);

            if (ClientRate == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (rClientRateId == null)
            {
                return NotFound();
            }

            ClientRate = await _context.ClientRates.FindAsync(rClientRateId);

            if (ClientRate != null)
            {
                _context.ClientRates.Remove(ClientRate);
                await _context.SaveChangesAsync();
            }
        
            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });
        }
    }
}
