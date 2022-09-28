using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;
using JW;

namespace iTech.Pages.Shared.Tickets;


public class _TicketListModel
{
    public IList<ClientTicket> ClientTickets { get; set; }

    public int rCompanyId { get; set; }

    public int rClientId { get; set; }

    public int? rStatus { get; set; }

    public int rPage { get; set; } = 1;

    public Pager Pager { get; set; }

}
