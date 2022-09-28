using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;
using JW;

namespace iTech.Admin.Pages.Clients.Tickets.Emails
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicketEmail> Email { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientTicketId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rPage { get; set; }

        public Pager Pager { get; set; }

        public async Task OnGetAsync()
        {
            if (rClientTicketId > 0)
            {
                Email = await _context.ClientTicketEmails
                    .Include(c => c.ClientTicket)
                    .Include(c => c.ClientTicket.ClientTicketStatus)
                    .Include(c => c.PrivacyType)
                    .Where(c => c.ClientTicketId == rClientTicketId)
                    .ToListAsync();
            }
            else
            {
                if (rClientId > 0)
                {

                    Email = await _context.ClientTicketEmails
                        .Include(c => c.ClientTicket)
                        .Include(c => c.ClientTicket.ClientTicketStatus)
                        .Include(c => c.PrivacyType)
                        .Where(c => c.ClientTicket.ClientId == rClientId)
                        .ToListAsync();
                }
                else
                {
                    if (rCompanyId > 0)
                    {
                        Email = await _context.ClientTicketEmails
                            .Include(c => c.ClientTicket)
                            .Include(c => c.ClientTicket.ClientTicketStatus)
                            .Include(c => c.PrivacyType)
                            .Include(c => c.ClientTicket.Client.CompanyId == rCompanyId)
                            .ToListAsync();

                    }
                }
            }

            int TotalCount = Email.Count();

            Pager = new JW.Pager(TotalCount, rPage, 100);

            Email = Email
                .OrderByDescending(c => c.Date)
                .Skip((Pager.CurrentPage - 1) * Pager.PageSize)
                .Take(Pager.PageSize)
                .ToList();



        }
    }
}
