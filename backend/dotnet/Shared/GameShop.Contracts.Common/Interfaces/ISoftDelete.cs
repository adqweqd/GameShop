namespace GameShop.Contracts.Common.Interfaces;

public interface ISoftDelete
{
    bool IsDeleted { get; set; }      
    
    DateTimeOffset? DeletedDt { get; set; }
    
    string? DeletedReason { get; set; } 
}