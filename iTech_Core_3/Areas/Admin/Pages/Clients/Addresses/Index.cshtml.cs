using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Addresses
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientAddress> ClientAddress { get; set; }

        public async Task OnGetAsync(int rCompanyId, int rClientId)
        {
            ClientAddress = await _context.ClientAddresses
                .Include(c => c.Client)
                .Include(c => c.State).ToListAsync();
        }
    }
}
