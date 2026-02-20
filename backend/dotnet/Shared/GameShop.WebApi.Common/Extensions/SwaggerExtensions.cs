using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using NSwag.Generation.Processors;

namespace GameShop.WebApi.Common.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddNSwag(this IServiceCollection services)
    {
        services.AddOpenApiDocument(options =>
        {
            options.DocumentName = "v1";
            options.Version = "v1";
            options.Title = "Steam Store API";
            options.Description = "API магазина ключей";
            
            options.UseControllerSummaryAsTagDescription = true; 

            options.OperationProcessors.Add(new OperationSummaryAndDescriptionProcessor());
        });

        return services;
    }

    public static IApplicationBuilder UseNSwag(this IApplicationBuilder app)
    {
        app.UseOpenApi(); 
        
        app.UseSwaggerUi(options =>
        {
            options.DocumentTitle = "Store API Swagger";
        });

        return app;
    }
}