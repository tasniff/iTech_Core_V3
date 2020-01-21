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
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicketEmail> Email { get;set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientTicketId { get; set; }

        public async Task OnGetAsync()
        {
            Email = await _context.ClientTicketEmails
                .Include(c => c.ClientTicket)
                .Include(c => c.PrivacyType)
                .Where(c => c.ClientTicketId == rClientTicketId)
                .OrderByDescending(c => c.Date)
                .ToListAsync();
        }
    }
}
