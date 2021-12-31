using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices.Totals
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientInvoiceTotal ClientInvoiceTotal { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ClientInvoiceTotal = await _context.ClientInvoiceTotals
                .Include(c => c.ClientInvoice)
                .Include(c => c.ClientRate).FirstOrDefaultAsync(m => m.ClientInvoiceId == id);

            if (ClientInvoiceTotal == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ClientInvoiceTotal = await _context.ClientInvoiceTotals.FindAsync(id);

            if (ClientInvoiceTotal != null)
            {
                _context.ClientInvoiceTotals.Remove(ClientInvoiceTotal);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
