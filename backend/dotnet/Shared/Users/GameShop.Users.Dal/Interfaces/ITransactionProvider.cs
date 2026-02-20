using GameShop.Dal.Common.Interfaces;
using GameShop.Portal.Dal.Persistence;
using GameShop.SharedContracts.Common;
using GameShop.Users.Contracts.Entities.Transactions;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.Users.SharedContracts.Requests;

namespace GameShop.Users.Dal.Interfaces;

public interface ITransactionProvider : IBaseProvider<Transaction, int, IPortalDbContext>
{
    Task<Transaction> RegisterPaymentAsync(
        Guid userId, 
        decimal amount, 
        string externalTransactionId, 
        TransactionStatus status);

    Task<Transaction> RegisterRefundAsync(
        Guid userId, 
        int originalOrderId, 
        decimal amount, 
        string reason);
        
    Task<PaginatedList<Transaction>> GetHistoryAsync(GetTransactionRequest request);
}