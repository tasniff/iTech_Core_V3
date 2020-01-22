using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech.Areas.Pages.Clients.Domains
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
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
            ViewData["ClientId"] = new ClientRepo(_context).GetClientSelectListByClientId(rClientId);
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

            _context.Attach(ClientDomain).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientDomainExists(ClientDomain.ClientDomainId))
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

        private bool ClientDomainExists(int id)
        {
            return _context.ClientDomains.Any(e => e.ClientDomainId == id);
        }
    }
}
