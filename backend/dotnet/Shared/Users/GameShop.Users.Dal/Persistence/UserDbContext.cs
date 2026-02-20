using System.Reflection;
using GameShop.Dal.Common.Interfaces;
using GameShop.Users.Contracts.Entities.Users;
using GameShop.Users.Contracts.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Users.Dal.Persistence;


public class UserDbContext : DbContext, IUserDbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) :
                                                    base(options)
    {
    }
    
    public DbSet<User> Users { get; init; }
    public DbSet<Transaction> Transactions { get; init; }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        
        
    }
}