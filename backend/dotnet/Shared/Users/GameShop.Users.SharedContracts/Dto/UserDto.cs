namespace GameShop.Users.SharedContracts.Dto;


public record UserDto(
    Guid Id, 
    string SteamId, 
    string Username, 
    string? AvatarUrl, 
    string Role     
);   