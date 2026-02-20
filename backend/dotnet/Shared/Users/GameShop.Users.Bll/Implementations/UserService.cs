using GameShop.Dal.Common.ValueObjects;
using GameShop.Users.Bll.Interfaces;
using GameShop.Users.Contracts.Entities.Users;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.Users.Dal.Interfaces;
using GameShop.Users.SharedContracts.Dto;
using GameShop.Users.SharedContracts.Requests;
using GameShop.WebApi.Common.Exceptions;
using MapsterMapper;
using Minio.Exceptions;

namespace GameShop.Users.Bll.Implementations;

public class UserService : IUserService
{
    private readonly IUserContext _userContext;
    private readonly IUserProvider _userProvider;
    private readonly IMapper _mapper;
    public UserService(IUserProvider userProvider, IMapper mapper, IUserContext userContext)
    {
        _userContext = userContext ?? throw new ArgumentNullException(nameof(userContext));
        _userProvider = userProvider ?? throw new ArgumentNullException(nameof(userProvider));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<UserDto> LoginOrRegisterAsync(string steamId, string username, string? avatarUrl)
    {
        var user = await _userProvider.GetBySteamIdAsync(steamId);

        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                SteamId = steamId,
                Username = username,
                AvatarUrl = avatarUrl,
                Role = UserRole.User,
                CreatedDt = DateTimeOffset.UtcNow,
                IsDeleted = false
            };
            await _userProvider.CreateAsync(user);
        }
        else
        {
            if (user.IsDeleted)
            {
                user.IsDeleted = false;
                user.DeletedDt = null;
            }

            if (user.Username != username || user.AvatarUrl != avatarUrl)
            {
                user.Username = username;
                user.AvatarUrl = avatarUrl;
                user.UpdatedDt = DateTimeOffset.UtcNow;
            }
            await _userProvider.UpdateAsync(user);
        } 
    
        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> GetProfileAsync(Guid userId)
    {
        var user = await _userProvider.GetAsync(userId, EntityTrackingType.NoTracking); 
        
        if (user == null || user.IsDeleted) 
            throw new EntityNotFoundException("User not found");

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> ChangeUserRoleAsync(Guid userId, UpdateRoleRequest request, IUserContext userContext)
    {
       
       if (userContext.Role != UserRole.Admin)
           throw new ForbiddenException();

       if (userContext.UserId == userId)
           throw new ForbiddenException("Cannot change your own role");

       var targetUser = await _userProvider.GetByIdAsync(userId);

       if (targetUser == null || targetUser.IsDeleted)
           throw new EntityNotFoundException("User not found");
       

       targetUser.Role = request.NewRole;
       targetUser.UpdatedDt = DateTimeOffset.UtcNow;

       await _userProvider.UpdateAsync(targetUser);
       return _mapper.Map<UserDto>(targetUser);
    }
}