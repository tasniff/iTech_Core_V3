using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientInvoiceWorksRepo
    {
        ApplicationDbContext _context;

        UbiDog.Helpers.DateAndTime.DateTimeHelper dthelper = new UbiDog.Helpers.DateAndTime.DateTimeHelper();

        public ClientInvoiceWorksRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CheckWorkIsLocked(int ClientTicketWorkId)
        {

            bool locked = true;

            var clientInvoiceWork = await _context.ClientInvoiceWorks
                .Where(c => c.ClientTicketWorkId == ClientTicketWorkId)
                .Where(c => c.ClientInvoice.Locked == true || c.ClientInvoice.Billed == true)
                .SingleOrDefaultAsync();

            if (clientInvoiceWork == null) locked = false;

            return locked;
        }


        public async Task<bool> ClearInvoiceWork(int invoiceid)
        {
            bool completed = false;

            try
            {
                _context.ClientInvoiceWorks.RemoveRange(
                     await _context.ClientInvoiceWorks.Where(c => c.ClientInvoiceId == invoiceid).ToListAsync()
                     );
                await _context.SaveChangesAsync();
                completed = true;
            }
            catch
            {
                completed = false;
            }

            return completed;
        }

        public async Task<List<int>> GetClientInvoiceWorkRates(int invoiceid)
        {
            List<int> rateids = new List<int>();

            rateids = await _context.ClientInvoiceWorks
                .Include(c => c.ClientTicketWork)
                .Where(c => c.ClientInvoiceId == invoiceid)
                .Select(c => c.ClientTicketWork.ClientRateId)
                .ToListAsync();

            return rateids;
        }

        public async Task<bool> AddClientInvoiceWorks(ClientInvoice invoice)
        {
            bool completed = false;

            DateTime startDate = dthelper.FirstDayOfMonth(invoice.StartDate);
            DateTime endDate = dthelper.LastDayOfMonth(invoice.EndDate);

            try
            {
                List<int> workIds = await _context.ClientTicketWorks
                    .Include(w => w.ClientTicket)
                    .Where(w => w.DateWorkDone >= startDate)
                    .Where(w => w.DateWorkDone < endDate.Date.AddDays(1))
                    .Where(w => w.ClientTicket.ClientId == invoice.ClientId)
                    .Select(w => w.ClientTicketWorkId)
                    .ToListAsync();


                List<ClientInvoiceWork> entries = new List<ClientInvoiceWork>();

                foreach (var workId in workIds)
                {
                    var entry = new ClientInvoiceWork { ClientInvoiceId = invoice.ClientInvoiceId, ClientTicketWorkId = workId };
                    entries.Add(entry);
                }

                await _context.ClientInvoiceWorks.AddRangeAsync(entries);
                await _context.SaveChangesAsync();

                completed = true;
            }
            catch
            {
                completed = false;
            }

            return completed;

        }

    }
}
