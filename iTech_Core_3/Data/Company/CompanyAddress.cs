using System;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class CompanyAddress
    {
        public CompanyAddress()
        {
            DateCreated = DateModified = DateTime.Now;
            IsBilling = false;
            Disabled = true;
        }

        public int CompanyAddressId { get; set; }

        public int CompanyId { get; set; }

        public bool Disabled { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Friendly Name")]
        public string Name { get; set; }

        [Display(Name = "Billing")]
        public bool IsBilling { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Address")]
        public string Address1 { get; set; }

        [StringLength(100)]
        [Display(Name = "Address")]
        public string Address2 { get; set; }

        [StringLength(100)]
        [Display(Name = "Address")]
        public string Address3 { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        public int StateId { get; set; }

        [Required]
        [StringLength(20)]
        public string Zip { get; set; }

        [Required]
        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(20)]
        public string Fax { get; set; }

        [Required]
        [StringLength(320)]
        public string Email { get; set; }

        [Display(Name = "Created")]
        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        [DataType(DataType.DateTime)]
        public DateTime DateModified { get; set; }

        public virtual Company Company { get; set; }
        public virtual State State { get; set; }

        //[Display(Name = "Address")]
        //public string FullAddress
        //{
        //    get
        //    {
        //        return (
        //            Address1 + Environment.NewLine +
        //            (Address2 != null ? Address2 + Environment.NewLine : "") +
        //            (Address3 != null ? Address3 + Environment.NewLine : "") +
        //            City + ", " + State.Name + " " + Zip
        //            );
        //    }
        //}
    }
}
