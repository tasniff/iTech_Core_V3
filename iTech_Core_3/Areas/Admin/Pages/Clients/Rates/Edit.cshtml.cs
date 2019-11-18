using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Rates
{
    public class EditModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public EditModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClientRate ClientRate { get; set; }

        public async Task<IActionResult> OnGetAsync(int rCompanyId, int rClientId, int rCompanyRateId)
        {

            ClientRate = await _context.ClientRates
                .Include(c => c.Client)
                .Include(c => c.CompanyRate)
                .Where(m => m.ClientId == rClientId)
                .Where(m => m.CompanyRateId == rCompanyRateId)
                .FirstOrDefaultAsync();

            if (ClientRate == null)
            {
                return NotFound();
            }
            ViewData["ClientId"] = new Global(_context).GetClientSelectListByClientId(rClientId);
            ViewData["CompanyRateId"] = new Global(_context).GetCompanyRatesSelectListByCompanyRateId(ClientRate.CompanyRateId);
            return Page();
        }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rClientRateId, int rCompanyId, int rClientId, int rCompanyRateId)
        {
            if (!ModelState.IsValid)
            {
                Global.Display_Message(DisplayMessageResult.Error, DisplayMessages.ModelStateInvalid, LogCode.ModelStateNotValid);
                return Page();
            }

            _context.Attach(ClientRate).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientRateExists(ClientRate.ClientId))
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

        private bool ClientRateExists(int id)
        {
            return _context.ClientRates.Any(e => e.ClientId == id);
        }
    }
}
