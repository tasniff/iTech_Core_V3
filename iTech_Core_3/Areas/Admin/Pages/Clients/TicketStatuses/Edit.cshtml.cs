using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.TicketStatuses
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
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
            ViewData["ClientId"] = new ClientRepo(_context).GetClientSelectListByClientId(rClientId);
            ViewData["TicketStatusTypeId"] = new SelectList(_context.TicketStatusTypes.Where(c => c.Disabled == false), "TicketStatusTypeId", "Name");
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

            _context.Attach(ClientTicketStatus).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientTicketStatusExists(ClientTicketStatus.ClientTicketStatusId))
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

        private bool ClientTicketStatusExists(int id)
        {
            return _context.ClientTicketStatuses.Any(e => e.ClientTicketStatusId == id);
        }
    }
}
