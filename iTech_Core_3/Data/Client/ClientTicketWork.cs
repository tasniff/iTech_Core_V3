using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientTicketWork
    {

        public ClientTicketWork()
        {
            if (Global.IsAuthenticated())
            {
                UserId = Global.GetUserId();
            }

            DateCreated = DateTime.Now;
            DateModified = DateTime.Now;
            DateWorkDone = DateTime.Now;
        }

        public int ClientTicketWorkId { get; set; }

        public int ClientTicketId { get; set; }

        [StringLength(450)]
        [Display(Name = "Ticket Owner")]
        public string UserId { get; set; }

        public int ClientRateId { get; set; }

        [Display(Name = "Date Work Done")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime DateWorkDone { get; set; }

        public double Hours { get; set; }

        [Required]
        [StringLength(255)]
        public string Summary { get; set; }

        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }


        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "Date Modified")]
        public DateTime DateModified { get; set; }

        [Display(Name = "Ticket")]
        public ClientTicket ClientTicket { get; set; }

        [Display(Name = "Owner")]
        public ApplicationUser ApplicationUser { get; set; }

        [Display(Name = "Client Rate")]
        public ClientRate ClientRate { get; set; }

    }
}
