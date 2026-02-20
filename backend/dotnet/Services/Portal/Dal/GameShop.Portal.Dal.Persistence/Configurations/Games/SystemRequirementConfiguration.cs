using GameShop.Portal.Contracts.Entities.Games;
using GameShop.Portal.Contracts.Entities.SystemRequirement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Games;

public class SystemRequirementConfiguration : IEntityTypeConfiguration<SystemRequirements>
{
    public void Configure(EntityTypeBuilder<SystemRequirements> builder)
    {
        builder.HasIndex(sr => sr.GameId).IsUnique();
    }
}