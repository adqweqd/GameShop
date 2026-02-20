using GameShop.Dal.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using GameShop.Users.Contracts.Entities.Users;
using GameShop.Users.Contracts.Entities.Transactions;

namespace GameShop.Users.Dal.Persistence;

public interface IUserDbContext : IBaseDbContext
{
    DbSet<User> Users { get; }
    DbSet<Transaction> Transactions { get; }
}