using GameShop.Users.Contracts.ValueObjects;
using GameShop.Users.SharedContracts.Dto;
using GameShop.Users.SharedContracts.Requests;

namespace GameShop.Users.Bll.Interfaces;

public interface IUserService
{
    Task<UserDto> LoginOrRegisterAsync(string steamId, string username, string? avatarUrl);

    Task<UserDto> GetProfileAsync(Guid userId);

    Task<UserDto> ChangeUserRoleAsync(Guid userId, UpdateRoleRequest request, IUserContext userContext);
}