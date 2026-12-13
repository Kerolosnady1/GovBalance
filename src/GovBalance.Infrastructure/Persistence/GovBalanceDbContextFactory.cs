using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GovBalance.Infrastructure.Persistence;

public class GovBalanceDbContextFactory : IDesignTimeDbContextFactory<GovBalanceDbContext>
{
    public GovBalanceDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("GOVBALANCE_CONNECTION_STRING")
            ?? "Server=localhost;Database=GovBalance;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        var optionsBuilder = new DbContextOptionsBuilder<GovBalanceDbContext>();
        optionsBuilder.UseSqlServer(
            connectionString,
            sql => sql.MigrationsAssembly(typeof(GovBalanceDbContext).Assembly.FullName));

        return new GovBalanceDbContext(optionsBuilder.Options);
    }
}
