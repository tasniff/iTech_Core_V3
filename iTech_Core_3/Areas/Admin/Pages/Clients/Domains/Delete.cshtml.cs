using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Pages.Clients.Domains
{
    public class DeleteModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public DeleteModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientDomain ClientDomain { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? rClientDomainId { get; set; }


        public async Task<IActionResult> OnGetAsync()
        {
            if (rClientDomainId == null)
            {
                return NotFound();
            }

            ClientDomain = await _context.ClientDomains
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.ClientDomainId == rClientDomainId);

            if (ClientDomain == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (rClientDomainId == null)
            {
                return NotFound();
            }

            ClientDomain = await _context.ClientDomains.FindAsync(rClientDomainId);

            if (ClientDomain != null)
            {
                _context.ClientDomains.Remove(ClientDomain);
                await _context.SaveChangesAsync();
            }
        
            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordDeleted);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });
        }
    }
}
