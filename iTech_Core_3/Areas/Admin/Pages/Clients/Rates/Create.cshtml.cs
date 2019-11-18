using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Rates
{
    public class CreateModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public CreateModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int rCompanyId, int rClientId)
        {
            ViewData["ClientId"] = new Global(_context).GetClientSelectListByClientId(rClientId);
            ViewData["CompanyRateId"] = new Global(_context).GetCompanyRatesNotAssignedToClient(rCompanyId, rClientId);
            return Page();
        }

        [BindProperty]
        public ClientRate ClientRate { get; set; }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rCompanyId, int rClientId)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ClientRates.Add(ClientRate);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });
        }
    }
}
