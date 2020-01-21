using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientTicketDataAccessLayer
    {
        ApplicationDbContext _context;

        public ClientTicketDataAccessLayer(ApplicationDbContext context)
        {
            _context = context;
        }

        public int AddTicket(ClientTicket ticket)
        {
            _context.ClientTickets.Add(ticket);
            _context.SaveChanges();
            return ticket.ClientTicketId;
        }
    }
}
