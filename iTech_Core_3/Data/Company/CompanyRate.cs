using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class CompanyRate
    {
        public CompanyRate()
        {
            DateCreated = DateModified = DateTime.Now;
            StartDate = DateTime.Now;
            Disabled = true;
        }


        public int CompanyRateId { get; set; }

        [Required]
        [Display(Name = "Company")]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(250)]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Disabled")]
        public bool Disabled { get; set; }

        [Display(Name = "Amount")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Display(Name = "Billing Type")]
        public int BillingTypeId { get; set; }

        [Display(Name = "Notes")]
        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Created")]
        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        [DataType(DataType.DateTime)]
        public DateTime DateModified { get; set; }

        public Company Company { get; set; }

        public BillingType BillingType { get; set; }

        public List<ClientRate> ClientRates { get; set; }



        public string NameForSelect
        {
            get
            {
                return Name + " (" + Amount + (BillingType == null ? "" :  "/" + BillingType.Name) + ")";
            }
        }


    }
}
