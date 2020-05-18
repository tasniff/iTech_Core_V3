using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices
{
    public class UnlockModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;
        ClientInvoiceRepo cirepo;

        public UnlockModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
            cirepo = new ClientInvoiceRepo(context);
        }


        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {

            bool completed = false;

            completed = await cirepo.Unlock(rClientInvoiceId);

            if (!completed)
            {
                Global.Display_Message(DisplayMessageResult.Error, "Could not unloack invoice");
                return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
            }

            Global.Display_Message(DisplayMessageResult.Success, "Invoice unlocked");
            return RedirectToPage("./Details", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });


        }


    }
}
