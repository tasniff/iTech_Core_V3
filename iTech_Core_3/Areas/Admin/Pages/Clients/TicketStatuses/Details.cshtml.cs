using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.TicketStatuses
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ClientTicketStatus ClientTicketStatus { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rClientTicketStatusId, int rCompanyId, int rClientId)
        {
            if (rClientTicketStatusId == null)
            {
                return NotFound();
            }

            ClientTicketStatus = await _context.ClientTicketStatuses
                .Include(c => c.Client)
                .Include(c => c.TicketStatusType).FirstOrDefaultAsync(m => m.ClientTicketStatusId == rClientTicketStatusId);

            if (ClientTicketStatus == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
