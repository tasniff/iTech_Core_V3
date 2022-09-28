using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JW;
using Microsoft.AspNetCore.Mvc;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets
{
    public class IndexDirectModel : PageModel
    {
        public readonly iTech.Data.ApplicationDbContext _context;

        public IndexDirectModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicket> ClientTicket { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]

        public int rClientId { get; set; }
        public Pager Pager { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? rStatus { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rPage { get; set; } = 1;


        public async Task OnGetAsync(int rCompanyId, int rClientId)
        {

            if (rClientId == 0)
            {
                ClientTicket = await _context.ClientTickets
                    .Include(c => c.Client)
                    .Include(c => c.ClientTicketStatus)
                    .Include(c => c.ClientTicketStatus.TicketStatusType)
                    .Where(c => c.Client.CompanyId == rCompanyId)
                    //.OrderBy(c => c.ClientTicketStatus.Order)
                    .OrderByDescending(c => c.IssueDate)
                    .ToListAsync();
            }
            else
            {
                ClientTicket = await _context.ClientTickets
                    .Include(c => c.Client)
                    .Include(c => c.ClientTicketStatus)
                    .Include(c => c.ClientTicketStatus.TicketStatusType)
                    .Where(c => c.ClientId == rClientId)
                    //.OrderBy(c => c.ClientTicketStatus.Order)
                    .OrderByDescending(c => c.IssueDate)
                    .ToListAsync();
            }

            

            if (rStatus > 0)
            {
                ClientTicket = ClientTicket.Where(c => c.ClientTicketStatus.TicketStatusTypeId == rStatus).ToList();
            }
            else
            {
                ClientTicket = ClientTicket.Where(c => c.ClientTicketStatus.TicketStatusTypeId != 3).ToList();
            }

            Pager = new Pager(ClientTicket.Count(), rPage, 100);


            ClientTicket = ClientTicket.Skip((Pager.CurrentPage - 1) * Pager.PageSize).Take(Pager.PageSize).ToList();

            //Pager.Pages = ClientTicket;

        }
    }
}
