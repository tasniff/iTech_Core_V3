using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices
{
    public class CreateModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public CreateModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ClientInvoice = new ClientInvoice();
            ViewData["ClientId"] = new ClientRepo(_context).GetClientSelectListByClientId(rClientId);
            ViewData["ClientAddressId"] = new ClientAddressRepo(_context).GetBillingAddresses(rClientId);
            ViewData["CompanyAddressId"] = new CompanyAddressRepo(_context).GetBillingAddresses(rCompanyId);
            return Page();
        }

        [BindProperty]
        public ClientInvoice ClientInvoice { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ClientInvoices.Add(ClientInvoice);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });
        }
    }
}
