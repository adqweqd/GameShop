using GameShop.Users.Contracts.Entities.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShop.Users.Dal.Persistence.Configurations.Transactions;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        
        // Enum для типа транзакции
        builder.Property(t => t.Type)
            .HasConversion<string>();
    }
}