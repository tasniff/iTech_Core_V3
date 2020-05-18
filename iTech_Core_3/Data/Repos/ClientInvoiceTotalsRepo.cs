using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace iTech.Data
{
    public class ClientInvoiceTotalsRepo
    {
        ApplicationDbContext _context;

        public ClientInvoiceTotalsRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Generate(int invoiceid)
        {
            bool completed = false;

            try
            {
                var invParam = new SqlParameter
                {
                    ParameterName = "InvoiceId",
                    Value = invoiceid
                };
                await _context.Database.ExecuteSqlCommandAsync("EXEC sp_GenerateClientInvoiceTotals @InvoiceId", invParam);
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
