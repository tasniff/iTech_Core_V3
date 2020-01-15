using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Admin.Pages.Clients.Tickets.Notes
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicketNote> ClientTicketNote { get;set; }

        public async Task OnGetAsync()
        {
            ClientTicketNote = await _context.ClientTicketNotes
                .Include(c => c.ApplicationUser)
                .Include(c => c.ClientTicket)
                .Include(c => c.PrivacyType).ToListAsync();
        }
    }
}
