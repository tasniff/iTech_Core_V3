using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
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
            ViewData["ClientId"] = new ClientRepo(_context).GetClientSelectListByCompanyId(rCompanyId, rClientId);
            ViewData["ClientTicketStatusId"] = new Global(_context).GetClientTicketStatusesSelectListByClientid(rClientId);
            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rCompanyId, int rClientId)
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(ClientTicket).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientTicketExists(ClientTicket.ClientTicketId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });

        }

        private bool ClientTicketExists(int id)
        {
            return _context.ClientTickets.Any(e => e.ClientTicketId == id);
        }
    }
}
