using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iTech.Data
{
    public class ClientTicketEmailRepo
    {
        private ApplicationDbContext _context;

        public ClientTicketEmailRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task <List<ClientTicketEmail>> GetAllEmails()
        {
            return await _context.ClientTicketEmails.ToListAsync();
        }

        //public async Task<bool> CheckEmailExists(string messageid)
        //{
        //    ClientTicketEmail note = await _context.ClientTicketEmails.FirstOrDefaultAsync(e => e.MessageId == messageid);
        //    if (note == null) return false;
        //    return true;
        //}

        public bool CheckEmailExists(string messageid)
        {
            ClientTicketEmail note = _context.ClientTicketEmails.FirstOrDefault(e => e.MessageId == messageid);
            if (note == null) return false;
            return true;
        }

        //public async Task<ClientTicketEmail> GetEmail(int emailid)
        //{
        //    return await _context.ClientTicketEmails.FindAsync(emailid);
        //}

        public ClientTicketEmail GetEmail(int emailid)
        {
            return _context.ClientTicketEmails.Find(emailid);
        }

        //public async Task<int> AddEmail(ClientTicketEmail note)
        //{
        //    _context.ClientTicketEmails.Add(note);
        //    await _context.SaveChangesAsync();

        //    int newid = note.ClientTicketEmailId;

        //    return newid;
        //}

        public int AddEmail(ClientTicketEmail note)
        {
            _context.ClientTicketEmails.Add(note);
            _context.SaveChanges();

            int newid = note.ClientTicketEmailId;

            return newid;
        }

        //public async Task<bool> UpdateEmail(ClientTicketEmail email)
        //{
        //    _context.Entry(email).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        //    await _context.SaveChangesAsync();
        //    return true;
        //}

        public bool UpdateEmail(ClientTicketEmail email)
        {
            _context.Entry(email).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            _context.SaveChanges();
            return true;
        }

        public async Task<bool> DeleteEmail(int emailid)
        {
            ClientTicketEmail note = _context.ClientTicketEmails.Find(emailid);
            if (note != null)
            {
                _context.ClientTicketEmails.Remove(note);
                await _context.SaveChangesAsync();
            }
            return true;
        }

        //public async Task<int> CheckReferences(List<string> references)
        //{
        //    int ticketid = await _context.ClientTicketEmails
        //        .Where(n => references.Contains(n.MessageId))
        //        .Select(n => n.ClientTicketId)
        //        .FirstOrDefaultAsync();
        //    return (ticketid);
        //}

        public int CheckReferences(string refstring)
        {
            List<string> references = refstring.Split(',').ToList();
            int ticketid = _context.ClientTicketEmails
                .Where(n => references.Contains(n.MessageId))
                .Select(n => n.ClientTicketId)
                .FirstOrDefault();
            return (ticketid);
        }

    }
}
