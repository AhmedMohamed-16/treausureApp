using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using TreasuryApp.Core.Models;

namespace TreasuryApp.Data
{
    /// <summary>
    /// EF Core DbContext for TreasuryApp, inherits from IdentityDbContext.
    /// </summary>
    public class TreasuryDbContext : IdentityDbContext<ApplicationUser>
    {
        public TreasuryDbContext() : base(new DbContextOptions<TreasuryDbContext>()) { }
        public TreasuryDbContext(DbContextOptions<TreasuryDbContext> options)
            : base(options)
        {
        }
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TreasuryDbContext(DbContextOptions<TreasuryDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Safe> Safes { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Counterparty> Counterparties { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
         public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = _httpContextAccessor?.HttpContext?.User?.Identity?.Name ?? "system";
            var timestamp = DateTime.UtcNow;

            var auditEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)
                .Select(e =>
                {
                    var audit = new AuditLog
                    {
                        Timestamp = timestamp,
                        UserName = userId,
                        EntityName = e.Entity.GetType().Name,
                        Action = e.State.ToString(),
                        BeforeJson = e.State == EntityState.Added ? null : JsonConvert.SerializeObject(e.OriginalValues.Properties.ToDictionary(p => p.Name, p => e.OriginalValues[p])),
                        AfterJson = e.State == EntityState.Deleted ? null : JsonConvert.SerializeObject(e.CurrentValues.Properties.ToDictionary(p => p.Name, p => e.CurrentValues[p]))
                    };
                    return audit;
                }).ToList();

            var result = await base.SaveChangesAsync(cancellationToken);

            if (auditEntries.Any())
            {
                AuditLogs.AddRange(auditEntries);
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Decimal precision for money
            builder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");

            // RowVersion concurrency token
            builder.Entity<Transaction>()
                .Property<byte[]>("RowVersion")
                .IsRowVersion();

            // Unique indexes
            builder.Entity<Currency>()
                .HasIndex(c => c.Code)
                .IsUnique();

            builder.Entity<BankAccount>()
                .HasIndex(b => b.AccountNumber)
                .IsUnique();

            // Relationships and cascade behaviors
            builder.Entity<Transaction>()
                .HasOne(t => t.Safe)
                .WithMany(s => s.Transactions)
                .HasForeignKey(t => t.SafeId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Transaction>()
                .HasOne(t => t.BankAccount)
                .WithMany(b => b.Transactions)
                .HasForeignKey(t => t.BankAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Transaction>()
                .HasOne(t => t.Counterparty)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CounterpartyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Transaction>()
                .HasOne(t => t.Currency)
                .WithMany() // or .WithMany(c => c.Transactions) if you add the property
                .HasForeignKey(t => t.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Attachment>()
                .HasOne(a => a.Transaction)
                .WithMany(t => t.Attachments)
                .HasForeignKey(a => a.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<AuditLog>()
                .HasOne(a => a.Transaction)
                .WithMany(t => t.AuditLogs)
                .HasForeignKey(a => a.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed initial data
            DataSeeder.Seed(builder);
        }
    }

    /// <summary>
    /// Application user for Identity.
    /// </summary>
    public class ApplicationUser : Microsoft.AspNetCore.Identity.IdentityUser
    {
        // Extend with custom properties if needed
    }
}