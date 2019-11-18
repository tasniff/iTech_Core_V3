using System;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class ClientRate
    {

        public ClientRate()
        {
            DateCreated = DateModified = DateTime.Now;
            Disabled = true;
        }

        public int ClientId { get; set; }

        public int CompanyRateId { get; set; }

        public bool Disabled { get; set; }

        [Required]
        [StringLength(250)]
        [Display(Name = "Friendly Name")]
        public string Name { get; set; }

        [Display(Name = "Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        public DateTime DateModified { get; set; }

        public Client Client { get; set; }

        public CompanyRate CompanyRate { get; set; }


    }
}
