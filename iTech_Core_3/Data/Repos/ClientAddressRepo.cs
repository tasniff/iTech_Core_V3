using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientAddressRepo
    {
        private readonly ApplicationDbContext _context;
        public ClientAddressRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="addressid"></param>
        /// <returns></returns>
        public SelectList GetAddresses(int clientid, int? addressid = null)
        {
            IEnumerable<ClientAddress> addresses = new List<ClientAddress>();

            addresses = _context.ClientAddresses
                .Where(c => c.ClientId == clientid)
                .Where(c => c.Disabled == false)
                .ToList();

            return new SelectList(addresses, "ClientAddressId", "Address1", addressid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="addressid"></param>
        /// <returns></returns>
        public SelectList GetBillingAddresses(int clientid, int? addressid = null)
        {
            IEnumerable<ClientAddress> addresses = new List<ClientAddress>();

            addresses = _context.ClientAddresses
                .Where(c => c.ClientId == clientid)
                .Where(c => c.Disabled == false)
                .Where(c => c.IsBilling == true)
                .ToList();

            return new SelectList(addresses, "ClientAddressId", "Address1", addressid);
        }

        public SelectList GetAddressById(int addressid)
        {
            IEnumerable<ClientAddress> addresses = new List<ClientAddress>();

            addresses = _context.ClientAddresses
                .Where(c => c.ClientAddressId == addressid)
                .ToList();

            return new SelectList(addresses, "ClientAddressId", "Address1");
        }

    }
}
