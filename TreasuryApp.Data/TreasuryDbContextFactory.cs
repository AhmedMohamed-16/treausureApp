using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;


namespace TreasuryApp.Data
{    /// <summary>
    /// Factory for creating TreasuryDbContext instances at design time.
    /// </summary>
public class TreasuryDbContextFactory : IDesignTimeDbContextFactory<TreasuryDbContext>
{
    public TreasuryDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TreasuryDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TreasuryAppDb;Trusted_Connection=True;MultipleActiveResultSets=true");
        return new TreasuryDbContext(optionsBuilder.Options);
    }
}
}