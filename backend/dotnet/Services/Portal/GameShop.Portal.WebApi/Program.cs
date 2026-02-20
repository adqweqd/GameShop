using GameShop.Bll.Common.Extensions;
using GameShop.Dal.Common.Extensions;
using GameShop.Messages.Common;
using GameShop.Portal.Bll.Implementation;
using GameShop.Portal.Dal.Implementation;
using GameShop.Portal.Dal.Persistence;
using GameShop.Portal.Dal.Persistence.Seeds;
using GameShop.Users.Common;
using GameShop.Users.Dal.Persistence;
using GameShop.WebApi.Common.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddNSwag();
builder.Services.AddDefaults(builder.Configuration);
builder.Services.AddMapsterCommon();
builder.Services.AddCentrifugoMessageService(builder.Configuration);


builder.Services.AddUserContext(builder.Configuration);
builder.Services.AddEasyCachingCommon(builder.Configuration);

builder.Services.AddDalProviders(builder.Configuration);
builder.Services.AddBllServices(builder.Configuration);

var app = builder.Build();

app.UseCustomExceptionHandler();

if (app.Environment.IsDevelopment()
    || app.Environment.IsCompose())
{
    app.UseNSwag();
    
    await app.ApplyMigrationsAsync<IUserDbContext>();
    await app.ApplyMigrationsAsync<IPortalDbContext>();
    
    
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<IPortalDbContext>();

    await PortalDbSeeder.SeedAsync(db);
}

app.UseDefaults();

app.UseAuthentication();
app.UseAuthorization();

app.UseUserContext();

app.UseHttpsRedirection();

app.MapControllers();


app.Run();
