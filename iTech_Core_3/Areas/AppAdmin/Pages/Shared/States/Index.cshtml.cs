using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace iTech.Areas.AppAdmin.Pages.Shared.States
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<State> State { get; set; }

        public async Task OnGetAsync()
        {
            State = await _context.States.ToListAsync();
        }
    }
}
