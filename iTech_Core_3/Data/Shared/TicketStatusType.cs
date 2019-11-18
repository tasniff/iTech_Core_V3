using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class TicketStatusType
    {
        public TicketStatusType()
        {
            DateCreated = DateModified = DateTime.Now;
            Disabled = true;
        }

        public int TicketStatusTypeId { get; set; }

        public bool Disabled { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Date Modified")]
        public DateTime DateModified { get; set; }

        public List<ClientTicketStatus> ClientTicketStatuses { get; set; }
    }
}
