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
    public class DetailsModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DetailsModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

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
                .Include(c => c.PrivacyType).FirstOrDefaultAsync(m => m.ClientTicketEmailId == rClientTicketNoteId);

            if (ClientTicketNote == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
