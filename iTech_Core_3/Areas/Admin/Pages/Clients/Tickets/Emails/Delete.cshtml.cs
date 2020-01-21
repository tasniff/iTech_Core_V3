using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Admin.Pages.Clients.Tickets.Emails
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientTicketEmail ClientTicketNote { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientTicketId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? rClientTicketNoteId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (rClientTicketNoteId == null)
            {
                return NotFound();
            }

            ClientTicketNote = await _context.ClientTicketEmails
                .Include(c => c.ClientTicket)
                .Include(c => c.PrivacyType).FirstOrDefaultAsync(m => m.ClientTicketNoteId == rClientTicketNoteId);

            if (ClientTicketNote == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (rClientTicketNoteId == null)
            {
                return NotFound();
            }

            ClientTicketNote = await _context.ClientTicketEmails.FindAsync(rClientTicketNoteId);

            if (ClientTicketNote != null)
            {
                _context.ClientTicketEmails.Remove(ClientTicketNote);
                await _context.SaveChangesAsync();
            }
        
            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientTicketId = rClientTicketId });
        }
    }
}
