using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Addresses
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientAddress ClientAddress { get; set; }

        public async Task<IActionResult> OnGetAsync(int? rClientAddressId, int rCompanyId, int rClientId)
        {
            if (rClientAddressId == null)
            {
                return NotFound();
            }

            ClientAddress = await _context.ClientAddresses
                .Include(c => c.Client)
                .Include(c => c.State).FirstOrDefaultAsync(m => m.ClientAddressId == rClientAddressId);

            if (ClientAddress == null)
            {
                return NotFound();
            }
            ViewData["ClientId"] = new ClientRepo(_context).GetClientSelectListByClientId(rClientId);
            ViewData["StateId"] = new SelectList(_context.States, "StateId", "AlphaCode");
            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rClientAddressId, int rCompanyId, int rClientId)
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(ClientAddress).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientAddressExists(ClientAddress.ClientAddressId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordUpdated);
            return RedirectToPage("./Details", new { rClientAddressId = rClientAddressId, rCompanyId = rCompanyId, rClientId = rClientId });
        }

        private bool ClientAddressExists(int id)
        {
            return _context.ClientAddresses.Any(e => e.ClientAddressId == id);
        }
    }
}
