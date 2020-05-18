using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace iTech.Data
{
    public class ClientInvoiceRepo
    {
        private ApplicationDbContext _context;
        public ClientInvoiceRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CheckLocked(int invoiceid)
        {
            bool locked = false;

            try
            {
                var invoice = await _context.ClientInvoices.FindAsync(invoiceid);
                if (invoice == null)
                {
                    locked = true;
                }
                else
                {
                    locked = invoice.Locked;
                }
                    
            }
            catch
            {
                locked = true;
            }

            return locked;
        }

        public async Task<bool> Unlock(int invoiceid)
        {
            bool completed = false;

            ClientInvoice invoice = _context.ClientInvoices.Find(invoiceid);

            if (invoice == null)
            {
                completed = false;
                return completed;
            }

            try
            {
                invoice.Locked = false;
                _context.Attach(invoice).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                completed = true;
            }
            catch
            {
                completed = false;
            }

            return completed;
        }
    }
}

