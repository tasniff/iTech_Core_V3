using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using iTech.Data;
using Microsoft.EntityFrameworkCore;

namespace iTech.Areas.Admin.Pages.Clients.Invoices
{
    public class GenerateModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public GenerateModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            ClearInvoiceWork();

            ClientInvoice invoice = await _context.ClientInvoices.FindAsync(rClientInvoiceId);

            DateTime startDate = Global.FirstDayOfMonth(invoice.StartDate);
            DateTime endDate = Global.LastDayOfMonth(invoice.EndDate);

            List<int> workIds = await _context.ClientTicketWorks
                .Include(w => w.ClientTicket)
                .Where(w => w.DateWorkDone >= startDate)
                .Where(w => w.DateWorkDone < endDate)
                .Where(w => w.ClientTicket.ClientId == invoice.ClientId)
                .Select(w => w.ClientTicketWorkId)
                .ToListAsync();


            List<ClientInvoiceWork> entries = new List<ClientInvoiceWork>();

            foreach (var workId in workIds)
            {
                var entry = new ClientInvoiceWork { ClientInvoiceId = rClientInvoiceId, ClientTicketWorkId = workId };
                entries.Add(entry);
            }

            await _context.ClientInvoiceWorks.AddRangeAsync(entries);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.InvoiceGenerated);

            return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });

        }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }

        private void ClearInvoiceWork()
        {
            _context.ClientInvoiceWorks.RemoveRange(
                _context.ClientInvoiceWorks.Where(c => c.ClientInvoiceId == rClientInvoiceId).ToList()
                );
            _context.SaveChangesAsync();
        }

    }


}

