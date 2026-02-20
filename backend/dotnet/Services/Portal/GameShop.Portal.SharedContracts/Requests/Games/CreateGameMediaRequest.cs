using GameShop.Portal.SharedContracts.ValueObjects;

namespace GameShop.Portal.SharedContracts.Requests.Games;

public record CreateGameMediaRequest( 
    string Url,
    MediaType Type);