using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Addresses
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ClientAddress ClientAddress { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rClientAddressId, int rCompanyId, int rClientId)
        {
            if (rClientAddressId == null)
            {
                return NotFound();
            }

            ClientAddress = await _context.ClientAddresses
                .Include(c => c.Client)
                .Include(c => c.State).FirstOrDefaultAsync(m => m.ClientAddressId == rClientAddressId);

            if (ClientAddress == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
