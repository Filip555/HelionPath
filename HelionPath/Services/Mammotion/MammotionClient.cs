using System.Net.Http.Json;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using HelionPath.Services.Mammotion.MammotionModels;

namespace HelionPath.Services.Mammotion
{
    public class MammotionClient : IMammotionClient
    {
        private const string ClientCredentialsGrantType = "client_credentials";
        private const string RefreshTokenGrantType = "refresh_token";

        private readonly HttpClient _httpClient;
        private readonly IMammotionTokenClient _tokenClient;
        private readonly MammotionOptions _options;
        private TokenResponse? _token;
        private DateTimeOffset _tokenExpiresAt = DateTimeOffset.MinValue;

        public MammotionClient(HttpClient httpClient, IMammotionTokenClient tokenClient, IOptions<MammotionOptions> options)
        {
            _httpClient = httpClient;
            _tokenClient = tokenClient;
            _options = options.Value;
        }

        public async Task<MowersResponse?> GetMowersAsync(CancellationToken cancellationToken = default)
        {
            return await GetFromMammotionAsync<MowersResponse>("/v1/mowers", cancellationToken);
        }

        public async Task<MowerResponse?> GetMowerAsync(string deviceId, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(deviceId))
                    return null;

                var encodedDeviceId = Uri.EscapeDataString(deviceId);
                return await GetFromMammotionAsync<MowerResponse>($"/v1/mower/{encodedDeviceId}", cancellationToken);
            }
            catch
            {
                return null;
            }
        }

        public async Task<WorkTasksResponse?> GetMowerPlanAsync(string deviceId, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(deviceId))
                    return null;

                var encodedDeviceId = Uri.EscapeDataString(deviceId);
                return await GetFromMammotionAsync<WorkTasksResponse>($"/v1/mower/{encodedDeviceId}/plan", cancellationToken);
            }
            catch
            {
                return null;
            }
        }

        public async Task<WorkActionResponse?> SendMowerActionAsync(WorkActionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.deviceId))
                    return null;

                return await PostToMammotionAsync<WorkActionResponse>("/v1/mower/action", request, cancellationToken);
            }
            catch
            {
                return null;
            }
        }

        private async Task<bool> PrepareAuthenticatedClientAsync(CancellationToken cancellationToken)
        {
            var token = await GetTokenAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(token))
                return false;

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return true;
        }

        private async Task<T?> GetFromMammotionAsync<T>(string requestUri, CancellationToken cancellationToken)
        {
            try
            {
                if (!await PrepareAuthenticatedClientAsync(cancellationToken))
                    return default;

                var response = await _httpClient.GetAsync(requestUri, cancellationToken);
                if (!response.IsSuccessStatusCode)
                    return default;

                return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            }
            catch
            {
                return default;
            }
        }

        private async Task<T?> PostToMammotionAsync<T>(string requestUri, object body, CancellationToken cancellationToken)
        {
            try
            {
                if (!await PrepareAuthenticatedClientAsync(cancellationToken))
                    return default;

                var response = await _httpClient.PostAsJsonAsync(requestUri, body, cancellationToken);
                if (!response.IsSuccessStatusCode)
                    return default;

                return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            }
            catch
            {
                return default;
            }
        }

        private async Task<string?> GetTokenAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_token?.AccessToken) && DateTimeOffset.UtcNow < _tokenExpiresAt)
                {
                    return _token.AccessToken;
                }

                if (string.IsNullOrWhiteSpace(_options.ClientId) || string.IsNullOrWhiteSpace(_options.ClientSecret))
                    return null;

                var form = BuildTokenRequestForm(_options.ClientId, _options.ClientSecret, _options.GrantType.Trim());
                if (form is null)
                    return null;

                _token = await _tokenClient.GetTokenAsync(_options.TokenEndpoint, form, cancellationToken);
                _tokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max((_token?.ExpiresIn ?? 0) - 60, 0));

                return _token?.AccessToken;
            }
            catch
            {
                return null;
            }
        }

        private List<KeyValuePair<string, string>>? BuildTokenRequestForm(string clientId, string clientSecret, string grantType)
        {
            var form = new List<KeyValuePair<string, string>>
            {
                new("client_id", clientId),
                new("client_secret", clientSecret),
                new("grant_type", grantType)
            };

            if (grantType.Equals(ClientCredentialsGrantType, StringComparison.OrdinalIgnoreCase))
            {
                return form;
            }

            if (!grantType.Equals(RefreshTokenGrantType, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var refreshToken = _options.RefreshToken ?? _token?.RefreshToken;

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return null;
            }

            form.Add(new("refresh_token", refreshToken));
            return form;
        }
    }
}
