using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices.Totals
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
        ViewData["ClientInvoiceId"] = new SelectList(_context.ClientInvoices, "ClientInvoiceId", "Name");
        ViewData["ClientRateId"] = new SelectList(_context.ClientRates, "ClientRateId", "Name");
            return Page();
        }

        [BindProperty]
        public ClientInvoiceTotal ClientInvoiceTotal { get; set; }

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ClientInvoiceTotals.Add(ClientInvoiceTotal);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
