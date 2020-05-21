using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iTech.Data;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.AspNetCore.Builder;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Tickets.Works
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientTicketWork ClientTicketWork { get; set; }

        public bool Locked { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(int rClientTicketWorkId, int rCompanyId, int rClientId, int rClientTicketId)
        {
            Locked = await new ClientInvoiceWorksRepo(_context).CheckWorkIsLocked(rClientTicketWorkId);

            if (!Locked)
            {
                ClientTicketWork = await _context.ClientTicketWorks
                    .Include(c => c.ApplicationUser)
                    .Include(c => c.ClientTicket)
                    .Include(c => c.ClientRate)
                    .Include(c => c.ClientRate.CompanyRate)
                    .FirstOrDefaultAsync(m => m.ClientTicketWorkId == rClientTicketWorkId);

                if (ClientTicketWork == null)
                {
                    return NotFound();
                }
                //ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id");
                //ViewData["ClientTicketId"] = new SelectList(_context.ClientTickets, "ClientTicketId", "Name");
                ViewData["ClientRateId"] = new Global(_context).GetClientRatesSelectListByClientId(rClientId);
            }
            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rCompanyId, int rClientId, int rClientTicketId)
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(ClientTicketWork).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientTicketWorkExists(ClientTicketWork.ClientTicketWorkId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId, rClientTicketId = rClientTicketId });
        }

        private bool ClientTicketWorkExists(int id)
        {
            return _context.ClientTicketWorks.Any(e => e.ClientTicketWorkId == id);
        }
    }
}
