using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientDomainRepo
    {
        private readonly ApplicationDbContext _context;
        public ClientDomainRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="domainid"></param>
        /// <returns></returns>
        public SelectList GetDomainsSelectList(int? domainid = null)
        {
            IEnumerable<ClientDomain> domains = new List<ClientDomain>();

            domains = _context.ClientDomains
                .ToList();

            return new SelectList(domains, "Domain", "Domain", domainid);
        }


    }
}
