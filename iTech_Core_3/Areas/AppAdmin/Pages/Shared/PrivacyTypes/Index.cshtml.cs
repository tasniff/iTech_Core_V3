using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using iTech.Data;

namespace iTech_Core_3.Areas.AppAdmin.Pages.Shared.PrivacyTypes
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<PrivacyType> PrivacyType { get;set; }

        public async Task OnGetAsync()
        {
            PrivacyType = await _context.PrivacyTypes.ToListAsync();
        }
    }
}
