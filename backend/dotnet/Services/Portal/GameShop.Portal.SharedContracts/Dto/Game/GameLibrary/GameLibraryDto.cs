namespace GameShop.Portal.SharedContracts.Dto.Game.GameLibrary;

public record GameLibraryDto(
    int PurchaseId,             
    DateTimeOffset PurchasedDt, 
    GameShortDto Game           
);