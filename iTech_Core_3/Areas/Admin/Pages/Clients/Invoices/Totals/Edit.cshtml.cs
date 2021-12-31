using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices.Totals
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientInvoiceId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientRateId { get; set; }

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientInvoiceTotal ClientInvoiceTotal { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {

            ClientInvoiceTotal = await _context.ClientInvoiceTotals
                .Include(c => c.ClientInvoice)
                .Include(c => c.ClientRate)
                .Where(c => c.ClientRateId == rClientRateId)
                .Where(c => c.ClientInvoiceId == rClientInvoiceId)
                .FirstOrDefaultAsync();

            if (ClientInvoiceTotal == null)
            {
                return NotFound();
            }
           
            //ViewData["ClientInvoiceId"] = new SelectList(_context.ClientInvoices, "ClientInvoiceId", "Name");
            //ViewData["ClientRateId"] = new SelectList(_context.ClientRates, "ClientRateId", "Name");

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            ClientInvoiceTotal.Total = ClientInvoiceTotal.Quantity * ClientInvoiceTotal.CompanyRate;

            _context.Attach(ClientInvoiceTotal).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientInvoiceTotalExists(ClientInvoiceTotal.ClientInvoiceId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientInvoiceId = rClientInvoiceId });
        }

        private bool ClientInvoiceTotalExists(int id)
        {
            return _context.ClientInvoiceTotals.Any(e => e.ClientInvoiceId == id);
        }
    }
}
