using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ClientTicket ClientTicket { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rClientTicketId, int rCompanyId, int rClientId)
        {
            if (rClientTicketId == null)
            {
                return NotFound();
            }

            ClientTicket = await _context.ClientTickets
                .Include(c => c.Client)
                .Include(c => c.ClientTicketStatus).FirstOrDefaultAsync(m => m.ClientTicketId == rClientTicketId);

            if (ClientTicket == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
