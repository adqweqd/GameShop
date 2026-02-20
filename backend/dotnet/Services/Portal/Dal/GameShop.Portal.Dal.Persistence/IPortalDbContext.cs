using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Contracts.Entities.CartUser;
using GameShop.Portal.Contracts.Entities.Comments;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Contracts.Entities.Genres;
using GameShop.Portal.Contracts.Entities.Notifications;
using GameShop.Portal.Contracts.Entities.Orders;
using GameShop.Portal.Contracts.Entities.SystemRequirement;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Portal.Dal.Persistence;

public interface IPortalDbContext: IBaseDbContext
{
    DbSet<Game> Games { get; }
    
    DbSet<Genre> Genres { get; }
    
    DbSet<GameKey> GameKeys { get; }
    
    DbSet<GameLocalization> GameLocalizations { get; }
    
    DbSet<GameMedia> GameMedia { get; }
    
    DbSet<SystemRequirements>  SystemRequirements { get; }
    
    DbSet<Order>  Orders { get; }

    DbSet<OrderItem>  OrderItems { get; }
    
    DbSet<CommentVote>  CommentVotes { get; }
    
    DbSet<Comment> Comments { get; }
    
    DbSet<Cart> Carts { get; }
    
    DbSet<CartItem> CartItems { get; }
    
    DbSet<GameLibrary> GameLibraries { get; }
    
    DbSet<Notification> Notifications { get; }
}