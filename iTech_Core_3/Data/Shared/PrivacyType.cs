using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class PrivacyType
    {

        public PrivacyType()
        {
            Disabled = true;
            DateCreated = DateModified = DateTime.Now;
            Order = 999;
        }


        public int PrivacyTypeId { get; set; }

        public bool Disabled { get; set; }

        [StringLength(255)]
        public string Name { get; set; }

        public int Order { get; set; } = 999;

        [Display(Name = "Created")]
        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Modified")]
        [DataType(DataType.DateTime)]
        public DateTime DateModified { get; set; }

        public virtual List<ClientTicketEmail> ClientTicketEmails { get; set; }
    }
}
