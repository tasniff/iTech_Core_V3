using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace iTech.Data
{
    public class Client
    {

        public Client()
        {
            DateCreated = DateModified = DateTime.Now;
            Disabled = true;
        }

        public int ClientId { get; set; }

        [Display(Name = "Company")]
        public int CompanyId { get; set; } = 1;

        [Display(Name = "Disabled")]
        public bool Disabled { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Client")]
        public string Name { get; set; }

        [Display(Name = "Notes")]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }

        [Display(Name = "Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        public DateTime DateModified { get; set; }

        public virtual Company Company { get; set; }

        public List<ClientAddress> ClientAddresses { get; set; }

        public List<ClientRate> ClientRates { get; set; }

        public List<ClientTicketStatus> ClientTicketStatuses { get; set; }

        public List<ClientTicket> ClientTickets { get; set; }
        public List<ClientDomain> ClientDomains { get; set; }
    }


    public class ClientDataAccessLayer
    {
        private ApplicationDbContext _context;

        public ClientDataAccessLayer(ApplicationDbContext context)
        {
            _context = context;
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
