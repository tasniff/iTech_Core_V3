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
    public class ClearWorkModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;
        ClientInvoiceWorksRepo ciwrepo;

        public ClearWorkModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
            ciwrepo = new ClientInvoiceWorksRepo(_context);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            bool completed = false;
            bool locked = false;


            if (locked)
            {
                Global.Display_Message(DisplayMessageResult.Error, "Could not clear invoice work due to it being locked");
                return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
            }

            completed = await ciwrepo.ClearInvoiceWork(rClientInvoiceId);

            if (!completed)
            {
                Global.Display_Message(DisplayMessageResult.Error, "Could not clear invoice work");
                return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
            }


            Global.Display_Message(DisplayMessageResult.Success, "Invoice Work Cleared");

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

