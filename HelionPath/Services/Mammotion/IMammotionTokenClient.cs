using HelionPath.Services.Mammotion.MammotionModels;

namespace HelionPath.Services.Mammotion
{
    public interface IMammotionTokenClient
    {
        Task<TokenResponse?> GetTokenAsync(
            string tokenEndpoint,
            IReadOnlyCollection<KeyValuePair<string, string>> form,
            CancellationToken cancellationToken = default);
    }
}
