namespace GameShop.SharedContracts.Common;

public record PaginatedList<T>(
    IList<T> Items,
    int? Take,
    int? Skip,
    int TotalCount);