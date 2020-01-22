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
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientInvoice ClientInvoice { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {

            ClientInvoice = await _context.ClientInvoices
                .Include(c => c.Client)
                .Include(c => c.ClientAddress)
                .Include(c => c.CompanyAddress)
                .FirstOrDefaultAsync(m => m.ClientInvoiceId == rClientInvoiceId);

            if (ClientInvoice == null)
            {
                return NotFound();
            }

            ViewData["ClientId"] = new ClientRepo(_context).GetClientSelectListByClientId(rClientId);

            if (ClientInvoice.Billed)
            {
                ViewData["ClientAddressId"] = new ClientAddressRepo(_context).GetAddressById(ClientInvoice.ClientAddressId);
                ViewData["CompanyAddressId"] = new CompanyAddressRepo(_context).GetAddressById(ClientInvoice.CompanyAddressId);
            }
            else
            {
                ViewData["ClientAddressId"] = new ClientAddressRepo(_context).GetBillingAddresses(rClientId, ClientInvoice.ClientAddressId);
                ViewData["CompanyAddressId"] = new CompanyAddressRepo(_context).GetBillingAddresses(rCompanyId, ClientInvoice.CompanyAddressId);
            }

            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(ClientInvoice).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientInvoiceExists(ClientInvoice.ClientInvoiceId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });
        }

        private bool ClientInvoiceExists(int id)
        {
            return _context.ClientInvoices.Any(e => e.ClientInvoiceId == id);
        }
    }
}
