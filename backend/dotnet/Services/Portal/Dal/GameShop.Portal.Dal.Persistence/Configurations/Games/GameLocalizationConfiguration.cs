using GameShop.Portal.Contracts.Entities.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Games;

public class GameLocalizationConfiguration : IEntityTypeConfiguration<GameLocalization>
{
    public void Configure(EntityTypeBuilder<GameLocalization> builder)
    {
        builder.HasIndex(l => new { l.GameId, l.LanguageName });

    }
}