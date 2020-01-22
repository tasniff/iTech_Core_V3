using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class CompanyAddressRepo
    {
        private readonly ApplicationDbContext _context;

        public CompanyAddressRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public SelectList GetAddresses(int companyid, int? addressid = null)
        {
            IEnumerable<CompanyAddress> addresses = new List<CompanyAddress>();

            addresses = _context.CompanyAddresses
                .Where(c => c.CompanyId == companyid)
                .Where(c => c.Disabled == false)
                .ToList();

            return new SelectList(addresses, "CompanyAddressId", "Address1", addressid);
        }

        public SelectList GetBillingAddresses(int companyid, int? addressid = null)
        {
            IEnumerable<CompanyAddress> addresses = new List<CompanyAddress>();

            addresses = _context.CompanyAddresses
                .Where(c => c.CompanyId == companyid)
                .Where(c => c.Disabled == false)
                .Where(c => c.IsBilling == true)
                .ToList();

            return new SelectList(addresses, "CompanyAddressId", "Address1", addressid);
        }

        public SelectList GetAddressById(int addressid)
        {
            IEnumerable<CompanyAddress> addresses = new List<CompanyAddress>();

            addresses = _context.CompanyAddresses
                .Where(c => c.CompanyAddressId == addressid)
                .ToList();

            return new SelectList(addresses, "CompanyAddressId", "Address1");
        }

    }
}
