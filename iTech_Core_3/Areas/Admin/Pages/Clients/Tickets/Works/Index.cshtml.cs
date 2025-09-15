using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;
using System.Globalization;

namespace iTech.Areas.Admin.Pages.Clients.Tickets.Works
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;
        private UbiDog.Helpers.DateAndTime.DateTimeHelper datetimehelp = new UbiDog.Helpers.DateAndTime.DateTimeHelper();

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientTicketWork> ClientTicketWork { get; set; }

        public bool ShowTicket { get; set; } = true;

        public async Task OnGetAsync(int rCompanyId, int rClientId, int rClientTicketId, string sStartDate, string sEndDate, string rUserName)
        {

            DateTime startDate, endDate;

            if (DateTime.TryParse(sStartDate, out startDate))
            {
            }
            else
            {
                startDate = datetimehelp.FirstDayOfMonth(DateTime.Today).AddMonths(-4);
            }

            if (DateTime.TryParse(sEndDate, out endDate))
            {
            }
            else
            {
                endDate = datetimehelp.LastDayOfMonth(DateTime.Today);

            }


            startDate = new DateTime(startDate.Year, startDate.Month, startDate.Day, 0, 0, 0);
            endDate = new DateTime(endDate.Year, endDate.Month, endDate.Day, 23, 59, 59);


            if (rClientTicketId > 0)
            {

                //startDate = new DateTime(startDate.Year, 1, 1, 0, 0, 0);
                //endDate = new DateTime(endDate.Year, 12, 31, 23, 59, 59);

                ClientTicketWork = await _context.ClientTicketWorks
                    .Include(c => c.ApplicationUser)
                    .Include(c => c.ClientTicket)
                    .Include(c => c.ClientTicket.Client)
                    .Include(c => c.ClientRate)
                    .Include(c => c.ClientRate.CompanyRate)
                    .Where(c => c.ClientTicketId == rClientTicketId)
                    .ToListAsync();
                ShowTicket = false;

            }
            else if (rClientId > 0)
            {
                ClientTicketWork = await _context.ClientTicketWorks
                    .Include(c => c.ApplicationUser)
                    .Include(c => c.ClientTicket)
                    .Include(c => c.ClientTicket.Client)
                    .Include(c => c.ClientRate)
                    .Include(c => c.ClientRate.CompanyRate)
                    .Where(c => c.ClientTicket.ClientId == rClientId)
                    .ToListAsync();
            }
            else if (rCompanyId > 0)
            {
                ClientTicketWork = await _context.ClientTicketWorks
                    .Include(c => c.ApplicationUser)
                    .Include(c => c.ClientTicket)
                    .Include(c => c.ClientTicket.Client)
                    .Include(c => c.ClientRate)
                    .Include(c => c.ClientRate.CompanyRate)
                    .Where(c => c.ClientTicket.Client.CompanyId == rCompanyId)
                    .ToListAsync();
            }

            if (!String.IsNullOrEmpty(rUserName))
            {
                ClientTicketWork = ClientTicketWork.Where(u => u.ApplicationUser.UserName == rUserName).ToList();
            }

            ClientTicketWork = ClientTicketWork
                    .Where(c => c.DateWorkDone >= startDate)
                    .Where(c => c.DateWorkDone <= endDate)
                    .OrderByDescending(c => c.DateWorkDone)
                    .ThenByDescending(c => c.ClientTicketId)
                    .ToList();

            ViewData["sStartDate"] = startDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ViewData["sEndDate"] = endDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ViewData["rUserName"] = rUserName;

        }
    }
}
