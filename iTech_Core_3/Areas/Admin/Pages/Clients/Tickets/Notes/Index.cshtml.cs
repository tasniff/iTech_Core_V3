using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using iTech.Data;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets.Notes
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int rCompanyId, int rClientId, int rClientTicketId)
        {
            rcompanyId = rCompanyId;
            rclientId = rClientId;
            rclientTicketId = rClientTicketId;

            //ClientTicketNote = new ClientTicketNote();
            //ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
            //ViewData["ClientTicketId"] = new SelectList(_context.ClientTickets, "ClientTicketId", "Name");
            //ViewData["PrivacyTypeId"] = new SelectList(_context.PrivacyTypes, "PrivacyTypeId", "PrivacyTypeId");
            return Page();
        }

        [BindProperty]
        public ClientTicketNote ClientTicketNote { get; set; }

        public int rcompanyId { get; set; }
        public int rclientId { get; set; }
        public int rclientTicketId { get; set; }

        //// To protect from overposting attacks, please enable the specific properties you want to bind to, for
        //// more details see https://aka.ms/RazorPagesCRUD.
        //public async Task<IActionResult> OnPostAsync()
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return Page();
        //    }

        //    _context.ClientTicketNote.Add(ClientTicketNote);
        //    await _context.SaveChangesAsync();

        //    Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
        //    return RedirectToPage("./Index");
        //}
    }
}
