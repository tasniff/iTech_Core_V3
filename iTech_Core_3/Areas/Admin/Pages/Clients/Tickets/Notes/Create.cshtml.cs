using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using iTech.Data;

namespace iTech.Admin.Pages.Clients.Tickets.Notes
{
    public class CreateModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public CreateModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ClientTicketNote = new ClientTicketNote();
            ClientTicketNote.CreatorUserId = Global.GetUserId();
            ClientTicketNote.ClientTicketId = rClientTicketId;
            ViewData["PrivacyTypeId"] = new Global(_context).GetPrivacyTypes(null);
            return Page();
        }

        [BindProperty]
        public ClientTicketNote ClientTicketNote { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientTicketId { get; set; }



        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ClientTicketNotes.Add(ClientTicketNote);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientTicketId = rClientTicketId });
        }
    }
}
