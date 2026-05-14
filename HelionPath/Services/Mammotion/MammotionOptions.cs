namespace HelionPath.Services.Mammotion
{
    public class MammotionOptions
    {
        public const string SectionName = "Mammotion";

        public string ApiBase { get; set; } = "https://api-open.mammotion.com";

        public string TokenEndpoint { get; set; } = "https://id.mammotion.com/oauth2/token";

        public string GrantType { get; set; } = "client_credentials";

        public string? ClientId { get; set; }

        public string? ClientSecret { get; set; }

        public string? RefreshToken { get; set; }
    }
}
