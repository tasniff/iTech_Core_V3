using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class BillingType
    {
        public BillingType()
        {
            Disabled = true;
            DateCreated = DateModified = DateTime.Now;
        }

        [Display(Name = "Billing Type")]
        public int BillingTypeId { get; set; }

        public bool Disabled { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [StringLength(50)]
        public string Notes { get; set; }

        [Display(Name = "Created")]
        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        [DataType(DataType.DateTime)]
        public DateTime DateModified { get; set; }

        public List<CompanyRate> CompanyRates { get; set; }


    }
}
