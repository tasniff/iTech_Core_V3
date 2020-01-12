using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace iTech.Data
{
    public class ClientService
    {
        ClientDataAccessLayer layer;

        public ClientService(DbContextOptions<ApplicationDbContext> dbOptions)
        {
            layer = new ClientDataAccessLayer(new ApplicationDbContext(dbOptions));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="enabledOptions"></param>
        /// <returns></returns>
        public Task<List<Client>> GetAllByComanyId(int companyId, int enabledOptions)
        {
            return Task.FromResult(layer.GetAllByCompanyId(companyId, enabledOptions));
        }

        public void AddClient(Client client)
        {
            layer.AddClient(client);
        }

    }
}
