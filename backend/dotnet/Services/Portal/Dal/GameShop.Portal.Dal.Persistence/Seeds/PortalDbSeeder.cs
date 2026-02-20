using GameShop.Portal.Contracts.Entities.Games;

namespace GameShop.Portal.Dal.Persistence.Seeds;

public static class PortalDbSeeder
{
    public static async Task SeedAsync(IPortalDbContext db)
    {
        if (db.Set<Game>().Any())
            return;

        var games = new List<Game>
        {
            new()
            {
                Name = "Cyberpunk 2077",
                Description = "Open world RPG",
                Price = 1999,
                Developer = "CDPR",
                Publisher = "CDPR",
                ReleaseDate = new DateTimeOffset(2020,12,10,0,0,0,TimeSpan.Zero),
                RatingAvg = 4.2m,
                RatingCount = 12000
            },
            new()
            {
                Name = "Elden Ring",
                Description = "Souls-like RPG",
                Price = 2499,
                DiscountPercent = 20,
                DiscountUntil = DateTimeOffset.UtcNow.AddDays(30),
                Developer = "FromSoftware",
                Publisher = "Bandai Namco",
                ReleaseDate = new DateTimeOffset(2022,2,25,0,0,0,TimeSpan.Zero),
                RatingAvg = 4.8m,
                RatingCount = 54000
            }
        };

        db.Set<Game>().AddRange(games);
        await db.SaveChangesAsync();

        // теперь ключи (нужны Id игр)
        var keys = new List<GameKey>();

        foreach (var game in games)
        {
            for (int i = 0; i < 5; i++)
            {
                keys.Add(new GameKey
                {
                    GameId = game.Id,
                    KeyValue = KeyGenerator.Generate()
                });
            }
        }

        db.Set<GameKey>().AddRange(keys);
        await db.SaveChangesAsync();
    }
}
