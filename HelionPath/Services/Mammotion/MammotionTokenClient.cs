using System.Net.Http.Json;
using HelionPath.Services.Mammotion.MammotionModels;

namespace HelionPath.Services.Mammotion
{
    public class MammotionTokenClient : IMammotionTokenClient
    {
        private readonly HttpClient _httpClient;

        public MammotionTokenClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TokenResponse?> GetTokenAsync(
            string tokenEndpoint,
            IReadOnlyCollection<KeyValuePair<string, string>> form,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(form), cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var tokenResponse = await response.Content.ReadFromJsonAsync<TokenApiResponse>(cancellationToken: cancellationToken);
            return tokenResponse?.Data;
        }
    }
}
