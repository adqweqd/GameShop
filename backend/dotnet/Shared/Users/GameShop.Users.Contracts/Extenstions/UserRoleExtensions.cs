using GameShop.Users.Contracts.ValueObjects;

namespace GameShop.Users.Contracts.Extenstions;

public static class UserRoleExtensions
{
    // Просто превращаем Enum в строку и обратно, если нужно
    public static string GetRoleName(this UserRole role)
    {
        return role.ToString(); // Вернет "Admin" или "User"
    }
}