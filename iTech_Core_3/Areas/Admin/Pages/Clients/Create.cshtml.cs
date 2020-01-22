using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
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

            AddTicketStatuses(Client.ClientId);

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = Client.CompanyId });
        }

        public void AddTicketStatuses(int clientid)
        {
            try
            {
                List<ClientTicketStatus> statuses = new List<ClientTicketStatus>()
                {
                    new ClientTicketStatus { Disabled = false, ClientId = clientid, TicketStatusTypeId = 1, Name = "New", Order = 10},
                    new ClientTicketStatus { Disabled = false, ClientId = clientid, TicketStatusTypeId = 2, Name = "In-Progress", Order = 20},
                    new ClientTicketStatus { Disabled = false, ClientId = clientid, TicketStatusTypeId = 3, Name = "Closed", Order = 30 }
                };

                _context.ClientTicketStatuses.AddRange(statuses);
                _context.SaveChanges();
            }
            catch { }


        }
    }
}
