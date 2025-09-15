using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;
using JW;
using NuGet.Protocol.Plugins;

namespace iTech.Admin.Pages.Clients.Tickets.Emails
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicketEmail> EmailList { get; set; }

        public ClientTicketEmail Email { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientTicketId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rPage { get; set; }


        [BindProperty(SupportsGet = true)]
        public int? rEmailIdToArchive { get; set; }


        [BindProperty(SupportsGet = true)]
        public bool rIncludeArchived { get; set; } = false;

        public Pager Pager { get; set; }

        public async Task OnGetAsync()
        {
            if (rEmailIdToArchive != null)
            {

                Email = _context.ClientTicketEmails.Find(rEmailIdToArchive);

                if (Email != null)
                {

                    Email.Archived = true;

                    _context.Attach(Email).State = EntityState.Modified;

                    _context.SaveChanges();
                }

            }

            if (rClientTicketId > 0)
            {
                EmailList = await _context.ClientTicketEmails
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

                    EmailList = await _context.ClientTicketEmails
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
                        EmailList = await _context.ClientTicketEmails
                            .Include(c => c.ClientTicket)
                            .Include(c => c.ClientTicket.ClientTicketStatus)
                            .Include(c => c.PrivacyType)
                            .Include(c => c.ClientTicket.Client.CompanyId == rCompanyId)
                            .ToListAsync();

                    }
                }
            }

            if (rIncludeArchived == false)
            {
                //EmailList = EmailList.Where(c => c.Archived == false).ToList();

            }

            int TotalCount = EmailList.Count();

            Pager = new JW.Pager(TotalCount, rPage, 100);

            EmailList = EmailList
                .OrderByDescending(c => c.Date)
                .Skip((Pager.CurrentPage - 1) * Pager.PageSize)
                .Take(Pager.PageSize)
                .ToList();



        }



    }
}
