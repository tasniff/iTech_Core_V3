using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iTech.Data
{
    public class Company
    {
        public Company()
        {
            DateCreated = DateModified = DateTime.Now;
            Disabled = true;
            if (Global.IsAuthenticated())
            {
                UserId = Global.GetUserId();
            }
        }

        public int CompanyId { get; set; }

        [Required]
        [Display(Name = "User")]
        [StringLength(450)]
        public string UserId { get; set; }

        [Display(Name = "Disabled")]
        public bool Disabled { get; set; }

        [Required]
        [Display(Name = "Company Name")]
        [StringLength(255)]
        public string Name { get; set; }

        [Display(Name = "Notes")]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }

        [Column(TypeName = "datetime2")]
        [Display(Name = "Created")]
        public DateTime DateCreated { get; set; }

        [Column(TypeName = "datetime2")]
        [Display(Name = "Modified")]
        public DateTime DateModified { get; set; }

        public virtual ApplicationUser ApplicationUser { get; set; }

        public List<CompanyAddress> CompanyAddresses { get; set; }
        public List<CompanyRate> CompanyRates { get; set; }
        public List<Client> Clients { get; set; }


    }

}

