using iTech.Data;
using JW;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.ViewComponents;
public class TicketListViewComponent : ViewComponent
{
    public readonly iTech.Data.ApplicationDbContext _context;

    public TicketListViewComponent(iTech.Data.ApplicationDbContext context)
    {
        _context = context;

    }


    public IViewComponentResult Invoke(TicketListViewComponentModel model)
    {
        if (model.ClientId == 0)
        {

            if (model.Status == 0)
            {
                model.ClientTickets = _context.ClientTickets
                .Include(c => c.Client)
                .Include(c => c.ClientTicketStatus)
                .Include(c => c.ClientTicketEmails)
                .Include(c => c.ClientTicketWorks)
                .Include(c => c.ClientTicketStatus.TicketStatusType)
                .Where(c => c.Client.CompanyId == model.CompanyId)
                .Where(c => c.ClientTicketStatus.TicketStatusTypeId != 3)
                .ToList();

            }
            else
            {
                model.ClientTickets = _context.ClientTickets
                .Include(c => c.Client)
                .Include(c => c.ClientTicketStatus)
                .Include(c => c.ClientTicketEmails)
                .Include(c => c.ClientTicketWorks)
                .Include(c => c.ClientTicketStatus.TicketStatusType)
                .Where(c => c.Client.CompanyId == model.CompanyId)
                .Where(c => c.ClientTicketStatus.TicketStatusTypeId == model.Status)
                .ToList();


            }

        }
        else
        {
            if (model.Status == 0)
            {
                model.ClientTickets = _context.ClientTickets
                .Include(c => c.Client)
                .Include(c => c.ClientTicketStatus)
                .Include(c => c.ClientTicketEmails)
                .Include(c => c.ClientTicketWorks)
                .Include(c => c.ClientTicketStatus.TicketStatusType)
                .Where(c => c.ClientId == model.ClientId)
                .Where(c => c.ClientTicketStatus.TicketStatusTypeId != 3)
                .ToList();

            }
            else
            {
                model.ClientTickets = _context.ClientTickets
                .Include(c => c.Client)
                .Include(c => c.ClientTicketStatus)
                .Include(c => c.ClientTicketEmails)
                .Include(c => c.ClientTicketWorks)
                .Include(c => c.ClientTicketStatus.TicketStatusType)
                .Where(c => c.ClientId == model.ClientId)
                .Where(c => c.ClientTicketStatus.TicketStatusTypeId == model.Status)
                .ToList();


            }
        }


        //model.ClientTickets = model.ClientTickets.ToList();

        model.TotalCount = model.ClientTickets.Count();

        model.Pager = new JW.Pager(model.TotalCount, model.Page, 100);

        model.ClientTickets = model.ClientTickets
            .OrderByDescending(c => c.IssueDate)
            .Skip((model.Pager.CurrentPage - 1) * model.Pager.PageSize)
            .Take(model.Pager.PageSize)
            .ToList();





        return View(model);
    }
}



public class TicketListViewComponentModel
{

    public List<ClientTicket> ClientTickets { get; set; }

    public int CompanyId { get; set; }

    public int ClientId { get; set; }

    public Pager Pager { get; set; }

    public int Status { get; set; } = 0;

    public int Page { get; set; } = 1;

    public int TotalCount { get; set; } = 0;


}
