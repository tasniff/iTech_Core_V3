using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientDataAccessLayer
    {
        private ApplicationDbContext _context;

        public ClientDataAccessLayer(ApplicationDbContext context)
        {
            _context = context;
        }


        public int GetClientIdFromDomain(string domain)
        {
            int id = _context.ClientDomains
                .Where(d => d.Domain.ToLower().Trim() == domain.ToLower().Trim())
                .Select(d => d.ClientId)
                .FirstOrDefault();
            return id;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="enabledOption"></param>
        /// <returns>List<Client>()</returns>
        public List<Client> GetAllByCompanyId(int companyId, int enabledOption)
        {
            try
            {
                if (enabledOption == 3)
                {
                    return _context.Clients
                    .Include(c => c.Company)
                    .Where(c => c.CompanyId == companyId)
                    .ToList();
                }
                if (enabledOption == 2)
                {
                    return _context.Clients
                    .Include(c => c.Company)
                    .Where(c => c.Disabled == true)
                    .Where(c => c.CompanyId == companyId)
                    .ToList();
                }
                return _context.Clients
                .Include(c => c.Company)
                .Where(c => c.Disabled == false)
                .Where(c => c.CompanyId == companyId)
                .ToList();


            }
            catch
            {
                throw;
            }
        }

        public void AddClient(Client client)
        {
            try
            {
                _context.Clients.Add(client);
                _context.SaveChanges();
            }
            catch
            {
                throw;
            }
        }


    }
}
