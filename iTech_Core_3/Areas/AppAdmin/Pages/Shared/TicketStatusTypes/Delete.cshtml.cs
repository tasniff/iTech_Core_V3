using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.TicketStatusTypes
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            TicketStatusType = await _context.TicketStatusTypes.FindAsync(id);

            if (TicketStatusType != null)
            {
                _context.TicketStatusTypes.Remove(TicketStatusType);
                await _context.SaveChangesAsync();
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index");
        }
    }
}
