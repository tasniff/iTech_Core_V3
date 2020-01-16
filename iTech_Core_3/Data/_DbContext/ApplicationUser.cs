using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace iTech.Data
{
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            DateCreated = DateModified = DateTime.Now;
        }

        [StringLength(100)]
        public string FirstName { get; set; }

        [StringLength(100)]
        public string LastName { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? DOB { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime DateModified { get; set; }

        public List<Company> Companies { get; set; }

        public List<ClientTicketWork> ClientTicketWorks { get; set; }
        public List<ClientTicket> ClientTickets { get; set; }
        public List<ClientTicketNote> ClientTicketNotes { get; set; }


    }
}
