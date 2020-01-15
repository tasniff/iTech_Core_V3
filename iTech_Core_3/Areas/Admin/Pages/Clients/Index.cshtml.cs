using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace iTech_Core_3.Areas.Admin.Pages.Clients
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Client> Clients { get; set; }

        public async Task OnGetAsync(int rCompanyId)
        {
            Clients = await _context.Clients
                .Include(c => c.Company)
                .OrderBy(c => c.Disabled)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }
    }
}
