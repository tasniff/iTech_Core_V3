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
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ClientTicketWork ClientTicketWork { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rClientTicketWorkId, int rCompanyId, int rClientId, int rClientTicketId)
        {
            if (rClientTicketWorkId == null)
            {
                return NotFound();
            }

            ClientTicketWork = await _context.ClientTicketWorks
                .Include(c => c.ApplicationUser)
                .Include(c => c.ClientTicket)
                .Include(c => c.ClientRate)
                .Include(c => c.ClientRate.CompanyRate)
                .FirstOrDefaultAsync(m => m.ClientTicketWorkId == rClientTicketWorkId);

            if (ClientTicketWork == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
