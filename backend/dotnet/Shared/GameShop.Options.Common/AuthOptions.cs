namespace GameShop.Options.Common;

    public class AuthOptions
    {
        /// <summary>
        /// Секретный ключ Steam Web API. 
        /// </summary>
        public required string SteamApiKey { get; init; }
    }