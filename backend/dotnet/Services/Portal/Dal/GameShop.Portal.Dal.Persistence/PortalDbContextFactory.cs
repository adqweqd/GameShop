using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameShop.Portal.Dal.Persistence;

public sealed class PortalDbContextFactory
    : IDesignTimeDbContextFactory<PortalDbContext>
{
    public PortalDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("GAMESHOP_PORTAL_DB")
            ?? "Host=localhost;Port=5432;Database=GameShopDb;Username=admin;Password=admin;Include Error Detail=true";

        var options = new DbContextOptionsBuilder<PortalDbContext>()
            .UseNpgsql(
                connectionString,
                npgsql =>
                {
                    npgsql.MigrationsAssembly(typeof(PortalDbContext).Assembly.FullName);
                })
            .Options;

        return new PortalDbContext(options);
    }
}
