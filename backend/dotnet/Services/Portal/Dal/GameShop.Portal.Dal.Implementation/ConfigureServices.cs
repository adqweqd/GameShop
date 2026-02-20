using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GameShop.Dal.Common.Extensions;
using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Dal.Implementation.Cart;
using GameShop.Portal.Dal.Implementation.Comments;
using GameShop.Portal.Dal.Implementation.Games;
using GameShop.Portal.Dal.Implementation.Genres;
using GameShop.Portal.Dal.Implementation.Orders;
using GameShop.Portal.Dal.Interfaces.Cart;
using GameShop.Portal.Dal.Interfaces.Comment;
using GameShop.Portal.Dal.Interfaces.Game;
using GameShop.Portal.Dal.Interfaces.Genre;
using GameShop.Portal.Dal.Interfaces.Order;
using GameShop.Portal.Dal.Persistence;
namespace GameShop.Portal.Dal.Implementation;

public static class ConfigureServices
{
    public static IServiceCollection AddDalProviders(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPostgresDbContext<IPortalDbContext, PortalDbContext>(configuration);
        services.AddScoped<ICartProvider, CartProvider>();
        services.AddScoped<ICommentProvider, CommentProvider>();
        services.AddScoped<IGameLibraryProvider, GameLibraryProvider>();
        services.AddScoped<IGameProvider, GameProvider>();
        services.AddScoped<IGenreProvider, GenreProvider>();
        services.AddScoped<IOrderProvider, OrderProvider>();
        return services;
    }
}