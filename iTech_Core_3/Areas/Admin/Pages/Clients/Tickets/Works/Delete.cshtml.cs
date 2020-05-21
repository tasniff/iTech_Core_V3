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
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientTicketWork ClientTicketWork { get; set; }

        public bool Locked { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(int rClientTicketWorkId, int rCompanyId, int rClientId, int rClientTicketId)
        {
            Locked = await new ClientInvoiceWorksRepo(_context).CheckWorkIsLocked(rClientTicketWorkId);

            if (!Locked)
            {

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

            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? rClientTicketWorkId, int rCompanyId, int rClientId, int rClientTicketId)
        {
            if (rClientTicketWorkId == null)
            {
                return NotFound();
            }

            ClientTicketWork = await _context.ClientTicketWorks.FindAsync(rClientTicketWorkId);

            if (ClientTicketWork != null)
            {
                _context.ClientTicketWorks.Remove(ClientTicketWork);
                await _context.SaveChangesAsync();
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientTicketId = rClientTicketId });
        }
    }
}
