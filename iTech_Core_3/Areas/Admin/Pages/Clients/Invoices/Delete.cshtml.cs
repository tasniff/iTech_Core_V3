using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Admin.Pages.Clients.Invoices
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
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
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ClientInvoice = await _context.ClientInvoices.FindAsync(rClientInvoiceId);

            if (ClientInvoice != null)
            {
                _context.ClientInvoices.Remove(ClientInvoice);
                await _context.SaveChangesAsync();
            }
        
            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });
        }
    }
}
