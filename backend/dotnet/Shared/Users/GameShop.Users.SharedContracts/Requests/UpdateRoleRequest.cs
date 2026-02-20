using GameShop.Users.Contracts.ValueObjects;

namespace GameShop.Users.SharedContracts.Requests;

public record UpdateRoleRequest(
    UserRole NewRole
);