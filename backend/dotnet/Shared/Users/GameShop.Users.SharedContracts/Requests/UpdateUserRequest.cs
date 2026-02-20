namespace GameShop.Users.SharedContracts.Requests;

/// <summary>
/// Запрос на обновление никнейма.
/// Ситуация: Пользователь в личном кабинете меняет свое отображаемое имя.
/// </summary>
public record UpdateUserProfileRequest(
    string NewNickname 
);