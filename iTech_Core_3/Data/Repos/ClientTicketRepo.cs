using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientTicketRepo
    {
        ApplicationDbContext _context;

        public ClientTicketRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        //public async Task<int> AddTicket(ClientTicket ticket)
        //{
        //    _context.ClientTickets.Add(ticket);
        //    await _context.SaveChangesAsync();
        //    return ticket.ClientTicketId;
        //}

        public int AddTicket(ClientTicket ticket)
        {
            _context.ClientTickets.Add(ticket);
            _context.SaveChanges();
            return ticket.ClientTicketId;
        }


    }
}
