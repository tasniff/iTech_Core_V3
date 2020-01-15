using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicket> ClientTicket { get; set; }

        public async Task OnGetAsync(int rCompanyId, int rClientId)
        {
            ClientTicket = await _context.ClientTickets
                .Include(c => c.Client)
                .Include(c => c.ClientTicketStatus)
                .Include(c => c.ClientTicketStatus.TicketStatusType)
                .Where(c => c.ClientId == rClientId)
                .OrderBy(c => c.ClientTicketStatus.Order)
                .ThenByDescending(c => c.IssueDate)
                .ToListAsync();
        }
    }
}
