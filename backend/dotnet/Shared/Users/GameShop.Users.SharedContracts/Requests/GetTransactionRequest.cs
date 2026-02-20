using GameShop.Users.Contracts.ValueObjects;

namespace GameShop.Users.SharedContracts.Requests;

/// <summary>
/// Запрос истории транзакций.
/// </summary>
public record GetTransactionRequest(
    Guid UserId,
    TransactionType? Type, 
    DateTimeOffset? From,  
    DateTimeOffset? To,    
    int? Take,
    int? Skip
);