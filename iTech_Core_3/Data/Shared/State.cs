using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class State
    {
        public State()
        {
            Disabled = true;
            DateCreated = DateModified = DateTime.Now;

        }

        public int StateId { get; set; }

        public bool Disabled { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(5)]
        public string NumericCode { get; set; }

        [Required]
        [StringLength(5)]
        public string AlphaCode { get; set; }

        [Display(Name = "Created")]
        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        [DataType(DataType.DateTime)]
        public DateTime DateModified { get; set; }

        public List<CompanyAddress> CompanyAddresses { get; set; }
        public List<ClientAddress> ClientAddresses { get; set; }
    }
}
