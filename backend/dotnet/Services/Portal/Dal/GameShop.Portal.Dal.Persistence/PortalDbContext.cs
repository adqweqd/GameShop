using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Contracts.Entities.Genres;
using Microsoft.EntityFrameworkCore;
using GameShop.Dal.Common.Consts;
using System.Reflection;
using GameShop.Portal.Contracts.Entities.CartUser;
using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Portal.Contracts.Entities.Notifications;
using GameShop.Portal.Contracts.Entities.Orders;
using GameShop.Portal.Contracts.Entities.SystemRequirement;
using GameShop.Users.Contracts.Entities.Transactions;
using GameShop.Users.Contracts.Entities.Users;

namespace GameShop.Portal.Dal.Persistence;

public class PortalDbContext : DbContext, IPortalDbContext
{
    public PortalDbContext(DbContextOptions<PortalDbContext> options) :
                                                        base(options)
    {
    }
    
    public DbSet<Genre> Genres { get; init; }
    
    public DbSet<Game> Games { get; init; }
    
    public DbSet<GameKey>  GameKeys { get; init; }
    
    public DbSet<GameLocalization>  GameLocalizations { get; init; }
    
    public DbSet<GameMedia>  GameMedia { get; init; }
    
    public DbSet<SystemRequirements>  SystemRequirements { get; init; }
    
    public DbSet<Order> Orders { get; init; }
    
    public DbSet<OrderItem>  OrderItems { get; init; }
    
    public DbSet<CommentVote> CommentVotes { get; init; }
    
    public DbSet<Comment> Comments { get; init; }
    
    public DbSet<Cart> Carts { get; init; }
    
    public DbSet<CartItem>  CartItems { get; init; }
    
    public DbSet<GameLibrary> GameLibraries { get; init; }
    
    public DbSet<Notification> Notifications { get; init; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
            
        modelBuilder.Entity<User>()
                    .ToTable("users", DatabaseConsts.UserSchema);
        
        modelBuilder.Entity<Transaction>()
                    .ToTable("transactions", DatabaseConsts.UserSchema);
        
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        modelBuilder.Entity<Game>().HasQueryFilter(g => !g.IsDeleted);
        modelBuilder.Entity<GameKey>().HasQueryFilter(g => !g.IsDeleted);
        modelBuilder.Entity<Comment>().HasQueryFilter(g => !g.IsDeleted);
        
    }
}