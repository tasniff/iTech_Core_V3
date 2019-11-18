using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Clients
{
    public class CreateModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public CreateModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet(int rCompanyId)
        {
            Client = new Client();
            ViewData["CompanyId"] = new Global(_context).GetCompanySelectListByCompanyId(rCompanyId);
            return Page();
        }

        [BindProperty]
        public Client Client { get; set; }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Clients.Add(Client);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = Client.CompanyId });
        }
    }
}
