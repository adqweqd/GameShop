using GameShop.WebApi.Common.Exceptions;
using Microsoft.AspNetCore.Http;

namespace GameShop.Users.Contracts.ValueObjects;

public class UserContextAccessor : IUserContext
{
    private readonly UserContext? _userContext;

    public UserContextAccessor(IHttpContextAccessor httpContextAccessor)
    {
        var context = httpContextAccessor.HttpContext;
        
        if (context?.Items.TryGetValue("UserContext", out var value) == true
            && value is UserContext uc)
            _userContext = uc;
          
    }
    public Guid UserId => _userContext?.UserId ?? throw new UnauthorizedApiException();
    public string SteamId => _userContext?.SteamId ?? throw new UnauthorizedApiException();
    public string Username => _userContext?.Username ?? "Guest"; 
    public string? AvatarUrl => _userContext?.AvatarUrl;
    public UserRole Role => _userContext?.Role ?? throw new UnauthorizedApiException();
    public DateTimeOffset CreatedDt => _userContext?.CreatedDt ?? DateTimeOffset.MinValue;
    public DateTimeOffset? UpdatedDt => _userContext?.UpdatedDt;
}