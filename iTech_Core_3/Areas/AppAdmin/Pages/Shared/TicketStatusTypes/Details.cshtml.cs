using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.TicketStatusTypes
{
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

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
    }
}
