using GameShop.Bll.Common.Extensions;
using GameShop.Portal.Bll.Implementation.Cart;
using GameShop.Portal.Bll.Implementation.Comment;
using GameShop.Portal.Bll.Implementation.Game;
using GameShop.Portal.Bll.Implementation.Genre;
using GameShop.Portal.Bll.Implementation.Order;
using GameShop.Portal.Bll.Implementation.Payment;
using GameShop.Portal.Bll.Interfaces.Cart;
using GameShop.Portal.Bll.Interfaces.Comment;
using GameShop.Portal.Bll.Interfaces.Game;
using GameShop.Portal.Bll.Interfaces.Genre;
using GameShop.Portal.Bll.Interfaces.Order;
using GameShop.Portal.Bll.Interfaces.Payment;
using GameShop.Portal.Contracts.Entities.Games;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GameShop.Portal.Bll.Implementation;

public static class ConfigureServices
{
    public static IServiceCollection AddBllServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHangfireCommon(configuration);

        services.AddScoped<ICartService, CartService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IGameLibraryService, GameLibraryService>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IGenreService, GenreService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }
}