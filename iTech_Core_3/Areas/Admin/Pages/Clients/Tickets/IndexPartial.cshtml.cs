using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JW;
using Microsoft.AspNetCore.Mvc;

namespace iTech.Areas.Admin.Pages.Clients.Tickets;

public class IndexPartialModel : PageModel
{
    public readonly iTech.Data.ApplicationDbContext _context;

    public IndexPartialModel(iTech.Data.ApplicationDbContext context)
    {
        _context = context;

    }

    public IList<ClientTicket> ClientTickets { get; set; }

    [BindProperty(SupportsGet = true)]
    public int rCompanyId { get; set; } = 0;

    [BindProperty(SupportsGet = true)]

    public int rClientId { get; set; } = 0;
    public Pager Pager { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? rStatus { get; set; }

    [BindProperty(SupportsGet = true)]
    public int rPage { get; set; } = 1;

    public iTech.Pages.Shared.Tickets._TicketListModel TicketListModel = new iTech.Pages.Shared.Tickets._TicketListModel();


    public async Task OnGetAsync()
    {

        if (rClientId == 0)
        {
            ClientTickets = await _context.ClientTickets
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
            ClientTickets = await _context.ClientTickets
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
            ClientTickets = ClientTickets.Where(c => c.ClientTicketStatus.TicketStatusTypeId == rStatus).ToList();
        }
        else
        {
            ClientTickets = ClientTickets.Where(c => c.ClientTicketStatus.TicketStatusTypeId != 3).ToList();
        }

        Pager = new Pager(ClientTickets.Count(), rPage, 100);


        ClientTickets = ClientTickets.Skip((Pager.CurrentPage - 1) * Pager.PageSize).Take(Pager.PageSize).ToList();

        TicketListModel = new iTech.Pages.Shared.Tickets._TicketListModel()
        {
            rClientId = rClientId,
            rCompanyId = rCompanyId,
            rPage = rPage,
            rStatus = rStatus,
            ClientTickets = ClientTickets.ToList(),
            Pager = Pager
        };


        //Pager.Pages = ClientTicket;

    }
}
