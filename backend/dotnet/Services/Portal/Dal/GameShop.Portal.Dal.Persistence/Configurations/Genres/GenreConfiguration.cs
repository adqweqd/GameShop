using GameShop.Portal.Contracts.Entities.Genres;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Portal.Dal.Persistence.Configurations.Genres;


public class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        // Уникальный индекс на названии жанра
        builder.HasIndex(g => g.Name).IsUnique();
    }
}