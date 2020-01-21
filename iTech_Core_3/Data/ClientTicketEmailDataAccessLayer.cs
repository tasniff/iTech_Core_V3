using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientTicketEmailDataAccessLayer
    {
        private ApplicationDbContext _context;

        public ClientTicketEmailDataAccessLayer(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<ClientTicketEmail> GetAllEmails()
        {
            return _context.ClientTicketEmails.ToList();
        }

        public bool CheckEmailExists(string messageid)
        {
            ClientTicketEmail note = _context.ClientTicketEmails.FirstOrDefault(e => e.MessageId == messageid);
            if (note == null) return false;
            return true;
        }

        public ClientTicketEmail GetEmail(int emailid)
        {
            return _context.ClientTicketEmails.Find(emailid);
        }

        public int AddEmail(ClientTicketEmail note)
        {
            _context.ClientTicketEmails.Add(note);
            _context.SaveChanges();

            int newid = note.ClientTicketEmailId;

            return newid;
        }

        public void UpdateEmail(ClientTicketEmail email)
        {
            _context.Entry(email).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteEmail(int emailid)
        {
            ClientTicketEmail note = _context.ClientTicketEmails.Find(emailid);
            if (note != null)
            {
                _context.ClientTicketEmails.Remove(note);
                _context.SaveChanges();
            }
        }

        public int CheckReferences(List<string> references)
        {
            int ticketid = _context.ClientTicketEmails
                .Where(n => references.Contains(n.MessageId))
                .Select(n => n.ClientTicketId)
                .FirstOrDefault();
            return (ticketid);
        }

    }
}
