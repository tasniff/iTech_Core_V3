using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using iTech.Data;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets.Works
{
    public class CreateModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public CreateModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientTicketId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? rClientTicketEmailId { get; set; }

        public IActionResult OnGet()
        {
            ClientTicketWork = new ClientTicketWork();

            if (rClientTicketEmailId > 0)
            {
                ClientTicketEmail email = _context.ClientTicketEmails.Find(rClientTicketEmailId);
                if (email != null)
                {
                    ClientTicketWork.Notes = email.TextBody;
                    ClientTicketWork.DateWorkDone = email.Date;
                }
            }


            ClientTicketWork.ClientTicketId = rClientTicketId;
            ViewData["ClientRateId"] = new Global(_context).GetClientRatesSelectListByClientId(rClientId);
            return Page();
        }

        [BindProperty]
        public ClientTicketWork ClientTicketWork { get; set; }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ClientTicketWorks.Add(ClientTicketWork);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientTicketId = rClientTicketId });
        }
    }
}
