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
        //ClientInvoiceWorksRepo ciwrepo;
        ClientInvoiceTotalsRepo citrepo;
        ClientInvoiceRepo cirepo;

        public GenerateModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
            citrepo = new ClientInvoiceTotalsRepo(_context);
            cirepo = new ClientInvoiceRepo(_context);
            //ciwrepo = new ClientInvoiceWorksRepo(_context);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            bool completed = false;
            bool locked = false;

            locked = await cirepo.CheckLocked(rClientInvoiceId);

            if (locked)
            {
                Global.Display_Message(DisplayMessageResult.Error, "Could not generate invoice due to it being locked");
                return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
            }

            completed = await citrepo.Generate(rClientInvoiceId);

            if (!completed)
            {
                Global.Display_Message(DisplayMessageResult.Error, "Could not generate invoice");
                return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
            }

            //completed = await ciwrepo.ClearInvoiceWork(rClientInvoiceId);

            //if (!completed)
            //{
            //    Global.Display_Message(DisplayMessageResult.Error, "Could not clear invoice work");
            //    return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
            //}

            //ClientInvoice invoice = await _context.ClientInvoices.FindAsync(rClientInvoiceId);

            //completed = await ciwrepo.AddClientInvoiceWorks(invoice);

            //if (!completed)
            //{
            //    Global.Display_Message(DisplayMessageResult.Error, "Could not add client invoice works");
            //    return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
            //}

            //List<int> rateids = await ciwrepo.GetClientInvoiceWorkRates(rClientInvoiceId);


            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.InvoiceGenerated);

            return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });

        }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }



    }


}

