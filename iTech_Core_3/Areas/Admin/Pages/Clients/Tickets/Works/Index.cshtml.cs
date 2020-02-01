using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets.Works
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicketWork> ClientTicketWork { get;set; }

        public async Task OnGetAsync(int rCompanyId, int rClientId, int rClientTicketId)
        {
            ClientTicketWork = await _context.ClientTicketWorks
                .Include(c => c.ApplicationUser)
                .Include(c => c.ClientTicket)
                .Include(c => c.ClientRate)
                .Include(c => c.ClientRate.CompanyRate)
                .Where(c => c.ClientTicketId == rClientTicketId)
                .ToListAsync();
        }
    }
}
