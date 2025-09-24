using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TreasuryApp.Core.Models;

namespace TreasuryApp.Data
{
    /// <summary>
    /// Seeds initial data for TreasuryDbContext.
    /// </summary>
    public static class DataSeeder
    {
        public static void Seed(ModelBuilder builder)
        {
            // Seed currencies
            builder.Entity<Currency>().HasData(
                new Currency { CurrencyId = 1, Code = "EGP", Name = "Egyptian Pound", Symbol = "£" },
                new Currency { CurrencyId = 2, Code = "USD", Name = "US Dollar", Symbol = "$" },
                new Currency { CurrencyId = 3, Code = "EUR", Name = "Euro", Symbol = "€" }
            );

            // Seed roles
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "treasurer-role", Name = "Treasurer", NormalizedName = "TREASURER" },
                new IdentityRole { Id = "accountant-role", Name = "Accountant", NormalizedName = "ACCOUNTANT" },
                new IdentityRole { Id = "manager-role", Name = "Manager", NormalizedName = "MANAGER" }
            );
        }
    }
}