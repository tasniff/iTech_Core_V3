using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Admin.Pages.Clients.Tickets.Notes
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientTicketNote ClientTicketNote { get; set; }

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

            ClientTicketNote = await _context.ClientTicketNotes
                .Include(c => c.ApplicationUser)
                .Include(c => c.ClientTicket)
                .Include(c => c.PrivacyType)
                .FirstOrDefaultAsync(m => m.ClientTicketNoteId == rClientTicketNoteId);

            if (ClientTicketNote == null)
            {
                return NotFound();
            }
            ViewData["PrivacyTypeId"] = new Global(_context).GetPrivacyTypes(ClientTicketNote.PrivacyTypeId);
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

            _context.Attach(ClientTicketNote).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientTicketNoteExists(ClientTicketNote.ClientTicketNoteId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientTicketId = rClientTicketId });
        }

        private bool ClientTicketNoteExists(int id)
        {
            return _context.ClientTicketNotes.Any(e => e.ClientTicketNoteId == id);
        }
    }
}
