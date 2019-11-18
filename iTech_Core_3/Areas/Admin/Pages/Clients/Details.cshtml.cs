using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Client Client { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rClientId, int rCompanyId)
        {
            if (rClientId == null)
            {
                return NotFound();
            }

            Client = await _context.Clients
                .Include(c => c.Company).FirstOrDefaultAsync(m => m.ClientId == rClientId);

            if (Client == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
