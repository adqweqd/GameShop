using GameShop.Users.Dal.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameShop.Users.Dal;

public sealed class UserDbContextFactory
    : IDesignTimeDbContextFactory<UserDbContext>
{
    public UserDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("GAMESHOP_USERS_DB")
            ?? "Host=localhost;Port=5432;Database=GameShopDb;Username=admin;Password=admin;Include Error Detail=true";

        var options = new DbContextOptionsBuilder<UserDbContext>()
            .UseNpgsql(
                connectionString,
                npgsql =>
                {
                    npgsql.MigrationsAssembly(typeof(UserDbContext).Assembly.FullName);
                })
            .Options;

        return new UserDbContext(options);
    }
}