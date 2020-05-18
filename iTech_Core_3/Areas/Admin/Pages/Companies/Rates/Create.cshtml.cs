using iTech.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Threading.Tasks;

namespace iTech_Core_3.Areas.Admin.Pages.Companies.Rates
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
            CompanyRate = new CompanyRate();
            ViewData["BillingTypeId"] = new SelectList(_context.BillingTypes, "BillingTypeId", "Name");
            ViewData["CompanyId"] = new Global(_context).GetCompanySelectListByCompanyId(rCompanyId);
            return Page();
        }

        [BindProperty]
        public CompanyRate CompanyRate { get; set; }

        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int rCompanyId)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            //if (CompanyRate.EndDate != null)
            //{
            //    DateTime enddate = Convert.ToDateTime(CompanyRate.EndDate).AddDays(1).AddMilliseconds(-1);
            //    CompanyRate.EndDate = enddate;
            //}

            _context.CompanyRates.Add(CompanyRate);
            await _context.SaveChangesAsync();

            Global.Display_Message(DisplayMessageResult.Success, DisplayMessages.RecordCreated);
            return RedirectToPage("./Index", new { rCompanyId = rCompanyId });
        }
    }
}
