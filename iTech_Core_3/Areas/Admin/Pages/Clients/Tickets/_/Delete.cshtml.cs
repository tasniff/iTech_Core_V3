using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? rClientTicketId, int rCompanyId, int rClientId)
        {
            if (rClientTicketId == null)
            {
                return NotFound();
            }

            ClientTicket = await _context.ClientTickets.FindAsync(rClientTicketId);

            if (ClientTicket != null)
            {
                _context.ClientTickets.Remove(ClientTicket);
                await _context.SaveChangesAsync();
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });

        }
    }
}
