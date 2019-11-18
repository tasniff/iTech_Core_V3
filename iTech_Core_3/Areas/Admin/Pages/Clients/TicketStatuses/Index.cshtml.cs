using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.TicketStatuses
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicketStatus> ClientTicketStatus { get; set; }

        public async Task OnGetAsync(int rCompanyId, int rClientId)
        {
            ClientTicketStatus = await _context.ClientTicketStatuses
                .Include(c => c.Client)
                .Include(c => c.TicketStatusType)
                .Where(c => c.ClientId == rClientId)
                .OrderBy(c => c.Disabled)
                .ThenBy(c => c.Order)
                .ToListAsync();
        }
    }
}
