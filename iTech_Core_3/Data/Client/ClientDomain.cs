using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientDomain
    {

        public ClientDomain()
        {
            DateCreated = DateModified = DateTime.Now;
        }

        public int ClientDomainId { get; set; }

        public int ClientId { get; set; }

        public string Domain { get; set; }

        [Display(Name = "Created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [Display(Name = "Modified")]
        public DateTime DateModified { get; set; } = DateTime.Now;

        public Client Client { get; set; }

    }

}
