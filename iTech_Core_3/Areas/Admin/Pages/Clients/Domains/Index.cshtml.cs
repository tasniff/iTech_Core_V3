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
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ClientDomain> ClientDomain { get;set; }

        [BindProperty(SupportsGet = true)]
        public int rCompanyId { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public int rClientId { get; set; }


        public async Task OnGetAsync()
        {
            ClientDomain = await _context.ClientDomains
                .Where(c => c.ClientId == rClientId)
                .OrderBy(c => c.Domain)
                .Include(c => c.Client).ToListAsync();
        }
    }
}
