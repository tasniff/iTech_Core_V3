using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Rates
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

        public async Task<IActionResult> OnGetAsync(int rCompanyId, int rClientId, int rCompanyRateId)
        {
            ClientRate = await _context.ClientRates
                .Include(c => c.Client)
                .Include(c => c.CompanyRate)
                .Where(m => m.ClientId == rClientId)
                .Where(m => m.CompanyRateId == rCompanyRateId)
                .FirstOrDefaultAsync();

            if (ClientRate == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int rCompanyId, int rClientId, int rCompanyRateId)
        {

            ClientRate = await _context.ClientRates
                .Include(c => c.Client)
                .Include(c => c.CompanyRate)
                .Where(c => c.ClientId == rClientId)
                .Where(m => m.CompanyRateId == rCompanyRateId)
                .FirstOrDefaultAsync();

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
