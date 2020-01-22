using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients.Addresses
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
            ClientAddress = new ClientAddress();
            ViewData["ClientId"] = new ClientRepo(_context).GetClientSelectListByClientId(rClientId);
            ViewData["StateId"] = new SelectList(_context.States, "StateId", "AlphaCode");
            return Page();
        }

        [BindProperty]
        public ClientAddress ClientAddress { get; set; }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rCompanyId, int rClientId)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ClientAddresses.Add(ClientAddress);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId, rClientId = rClientId });
        }
    }
}
