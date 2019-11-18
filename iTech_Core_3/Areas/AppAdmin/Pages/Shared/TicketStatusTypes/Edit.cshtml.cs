using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.TicketStatusTypes
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TicketStatusType TicketStatusType { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rTicketStatusTypeId)
        {
            if (rTicketStatusTypeId == null)
            {
                return NotFound();
            }

            TicketStatusType = await _context.TicketStatusTypes.FirstOrDefaultAsync(m => m.TicketStatusTypeId == rTicketStatusTypeId);

            if (TicketStatusType == null)
            {
                return NotFound();
            }
            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(TicketStatusType).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TicketStatusTypeExists(TicketStatusType.TicketStatusTypeId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index");
        }

        private bool TicketStatusTypeExists(int id)
        {
            return _context.TicketStatusTypes.Any(e => e.TicketStatusTypeId == id);
        }
    }
}
