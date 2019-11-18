using iTech.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.BillingTypes
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<BillingType> BillingType { get; set; }

        public async Task OnGetAsync()
        {
            BillingType = await _context.BillingTypes.ToListAsync();
        }
    }
}
