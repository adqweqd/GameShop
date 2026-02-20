namespace GameShop.Users.Contracts.ValueObjects;

public class UserContext : IUserContext
{
    public required Guid UserId { get; init; }
    
    public required string SteamId { get; init; }
    
    public required string Username { get; init; }
    
    public required string? AvatarUrl { get; init; }
    
    public required UserRole Role { get; init; }
    
    public required DateTimeOffset CreatedDt { get; init; }
    
    public required DateTimeOffset? UpdatedDt { get; init; }
}
