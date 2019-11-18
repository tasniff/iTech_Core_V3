using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Rates
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ClientRate ClientRate { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rClientId)
        {
            if (rClientId == null)
            {
                return NotFound();
            }

            ClientRate = await _context.ClientRates
                .Include(c => c.Client)
                .Include(c => c.CompanyRate)
                .FirstOrDefaultAsync(m => m.ClientId == rClientId);

            if (ClientRate == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
