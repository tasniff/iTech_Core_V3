using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace iTech.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyAddress> CompanyAddresses { get; set; }
        public DbSet<CompanyRate> CompanyRates { get; set; }


        public DbSet<Client> Clients { get; set; }
        public DbSet<ClientTicket> ClientTickets { get; set; }
        public DbSet<ClientTicketWork> ClientTicketWorks { get; set; }
        public DbSet<ClientAddress> ClientAddresses { get; set; }
        public DbSet<ClientRate> ClientRates { get; set; }
        public DbSet<ClientTicketStatus> ClientTicketStatuses { get; set; }

        public DbSet<ClientTicketEmail> ClientTicketEmails { get; set; }

        public DbSet<ClientDomain> ClientDomains { get; set; }

        public DbSet<ClientInvoice> ClientInvoices { get; set; }
        public DbSet<ClientInvoiceWork> ClientInvoiceWorks { get; set; }

        public DbSet<ClientInvoiceTotal> ClientInvoiceTotals { get; set; }

        public DbSet<State> States { get; set; }
        public DbSet<BillingType> BillingTypes { get; set; }
        public DbSet<TicketStatusType> TicketStatusTypes { get; set; }


        public DbSet<PrivacyType> PrivacyTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("UserId");
                entity.HasMany(e => e.Companies).WithOne(e => e.ApplicationUser).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.ClientTicketWorks).WithOne(e => e.ApplicationUser).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.ClientTickets).WithOne(e => e.Owner).HasForeignKey(e => e.CreatorUserId).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Company>(entity =>
            {
                entity.HasKey(e => e.CompanyId);
                entity.Property(e => e.CompanyId).UseIdentityColumn();
                entity.HasOne(e => e.ApplicationUser).WithMany(e => e.Companies).HasForeignKey(e => e.UserId);
                entity.HasMany(e => e.CompanyAddresses).WithOne(e => e.Company).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.CompanyRates).WithOne(e => e.Company).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Clients).WithOne(e => e.Company).OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CompanyRate>(entity =>
            {
                entity.HasKey(e => e.CompanyRateId);
                entity.Property(e => e.CompanyRateId).UseIdentityColumn();
                entity.HasOne(e => e.Company).WithMany(e => e.CompanyRates).HasForeignKey(e => e.CompanyId);
                entity.HasMany(e => e.ClientRates).WithOne(e => e.CompanyRate).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CompanyAddress>(entity =>
            {
                entity.HasKey(e => e.CompanyAddressId);
                entity.HasMany(e => e.ClientInvoices).WithOne(e => e.CompanyAddress).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.ClientId);
                entity.Property(e => e.ClientId).UseIdentityColumn();
                entity.HasOne(e => e.Company).WithMany(e => e.Clients).HasForeignKey(e => e.CompanyId);
                entity.HasMany(e => e.ClientAddresses).WithOne(e => e.Client).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.ClientTicketStatuses).WithOne(e => e.Client).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.ClientTickets).WithOne(e => e.Client).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.ClientRates).WithOne(e => e.Client).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.ClientDomains).WithOne(e => e.Client).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.ClientInvoices).WithOne(e => e.Client).OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ClientTicket>(entity =>
            {
                entity.HasKey(e => e.ClientTicketId);
                entity.Property(e => e.ClientTicketId).UseIdentityColumn();
                entity.HasOne(e => e.Client).WithMany(e => e.ClientTickets).HasForeignKey(e => e.ClientId);
                entity.HasOne(e => e.ClientTicketStatus).WithMany(e => e.ClientTickets).HasForeignKey(e => e.ClientTicketStatusId);
                entity.HasMany(e => e.ClientTicketWorks).WithOne(e => e.ClientTicket).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.ClientTicketEmails).WithOne(e => e.ClientTicket).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Owner).WithMany(e => e.ClientTickets).HasForeignKey(e => e.CreatorUserId);
            });

            builder.Entity<ClientTicketWork>(entity =>
            {
                entity.HasKey(e => e.ClientTicketWorkId);
                entity.Property(e => e.ClientTicketWorkId).UseIdentityColumn();
                entity.HasOne(e => e.ClientTicket).WithMany(e => e.ClientTicketWorks).HasForeignKey(e => e.ClientTicketId);
                entity.HasOne(e => e.ClientRate).WithMany(e => e.ClientTicketWorks).HasForeignKey(e => e.ClientRateId);
                entity.HasOne(e => e.ApplicationUser).WithMany(e => e.ClientTicketWorks).HasForeignKey(e => e.UserId);
                entity.HasMany(e => e.ClientInvoiceWorks).WithOne(e => e.ClientTicketWork).OnDelete(DeleteBehavior.Restrict);

            });
            
            builder.Entity<ClientTicketEmail>(entity =>
            {
                entity.HasKey(e => e.ClientTicketEmailId);
                entity.Property(e => e.ClientTicketEmailId).UseIdentityColumn();
                entity.HasOne(e => e.ClientTicket).WithMany(e => e.ClientTicketEmails).HasForeignKey(e => e.ClientTicketId);
                entity.HasOne(e => e.PrivacyType).WithMany(e => e.ClientTicketEmails).HasForeignKey(e => e.PrivacyTypeId);
            });

            builder.Entity<ClientAddress>(entity =>
            {
                entity.HasKey(e => e.ClientAddressId);
                entity.Property(e => e.ClientAddressId).UseIdentityColumn();
                entity.HasOne(e => e.Client).WithMany(e => e.ClientAddresses).HasForeignKey(e => e.ClientId);
                entity.HasMany(e => e.ClientInvoices).WithOne(e => e.ClientAddress).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ClientRate>(entity =>
            {
                entity.HasKey(e => e.ClientRateId);
                entity.HasOne(e => e.Client).WithMany(e => e.ClientRates).HasForeignKey(e => e.ClientId);
                entity.HasOne(e => e.CompanyRate).WithMany(e => e.ClientRates).HasForeignKey(e => e.CompanyRateId);
                entity.HasMany(e => e.ClientTicketWorks).WithOne(e => e.ClientRate).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.ClientInvoiceTotals).WithOne(e => e.ClientRate).OnDelete(DeleteBehavior.Restrict);

            });

            builder.Entity<ClientTicketStatus>(entity =>
            {
                entity.HasKey(e => e.ClientTicketStatusId);
                entity.Property(e => e.ClientTicketStatusId).UseIdentityColumn();
                entity.HasOne(e => e.Client).WithMany(e => e.ClientTicketStatuses).HasForeignKey(e => e.ClientId);
                entity.HasOne(e => e.TicketStatusType).WithMany(e => e.ClientTicketStatuses).HasForeignKey(e => e.TicketStatusTypeId);
                entity.HasMany(e => e.ClientTickets).WithOne(e => e.ClientTicketStatus).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ClientDomain>(entity =>
            {
                entity.HasKey(e => e.ClientDomainId);
                entity.HasOne(e => e.Client).WithMany(e => e.ClientDomains).HasForeignKey(e => e.ClientId);
            });

            builder.Entity<ClientInvoice>(entity =>
            {
                entity.HasKey(e => e.ClientInvoiceId);
                entity.HasOne(e => e.Client).WithMany(e => e.ClientInvoices).HasForeignKey(e => e.ClientId);
                entity.HasOne(e => e.CompanyAddress).WithMany(e => e.ClientInvoices).HasForeignKey(e => e.CompanyAddressId);
                entity.HasOne(e => e.ClientAddress).WithMany(e => e.ClientInvoices).HasForeignKey(e => e.ClientAddressId);
                entity.HasMany(e => e.ClientInvoiceWorks).WithOne(e => e.ClientInvoice).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.ClientInvoiceTotals).WithOne(e => e.ClientInvoice).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ClientInvoiceWork>(entity =>
            {
                entity.HasKey(e => e.ClientInvoiceWorkId);
                entity.HasOne(e => e.ClientInvoice).WithMany(e => e.ClientInvoiceWorks).HasForeignKey(e => e.ClientInvoiceId);
                entity.HasOne(e => e.ClientTicketWork).WithMany(e => e.ClientInvoiceWorks).HasForeignKey(e => e.ClientTicketWorkId);
            });


            builder.Entity<ClientInvoiceTotal>(entity =>
            {
                entity.HasKey(e => new { e.ClientInvoiceId, e.ClientRateId });
                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 4)");
                entity.HasOne(e => e.ClientInvoice).WithMany(e => e.ClientInvoiceTotals).HasForeignKey(e => e.ClientInvoiceId);
                entity.HasOne(e => e.ClientRate).WithMany(e => e.ClientInvoiceTotals).HasForeignKey(e => e.ClientRateId);
            });

            builder.Entity<State>(entity =>
            {
                entity.HasKey(e => e.StateId);
                entity.Property(e => e.StateId).UseIdentityColumn();
                entity.HasMany(e => e.CompanyAddresses).WithOne(e => e.State).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.ClientAddresses).WithOne(e => e.State).OnDelete(DeleteBehavior.Restrict);

            });

            builder.Entity<BillingType>(entity =>
            {
                entity.HasKey(e => e.BillingTypeId);
                entity.Property(e => e.BillingTypeId).UseIdentityColumn();
                entity.HasMany(e => e.CompanyRates).WithOne(e => e.BillingType).OnDelete(DeleteBehavior.Restrict);

            });

            builder.Entity<TicketStatusType>(entity =>
            {
                entity.HasKey(e => e.TicketStatusTypeId);
                entity.Property(e => e.TicketStatusTypeId).UseIdentityColumn();
                entity.HasMany(e => e.ClientTicketStatuses).WithOne(e => e.TicketStatusType).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<PrivacyType>(entity =>
            {
                entity.HasKey(e => e.PrivacyTypeId);
                entity.Property(e => e.PrivacyTypeId).UseIdentityColumn();
                entity.HasMany(e => e.ClientTicketEmails).WithOne(e => e.PrivacyType).OnDelete(DeleteBehavior.Restrict);

            });


        }
    }
}