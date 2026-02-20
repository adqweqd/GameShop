namespace GameShop.Portal.SharedContracts.Requests.Games;

public record CreateGameLocalizationRequest(
    string LanguageName,
    bool Ui,
    bool Audio,
    bool Subtitles
);