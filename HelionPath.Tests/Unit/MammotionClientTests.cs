using System.Net;
using System.Text;
using HelionPath.Services.Mammotion;
using HelionPath.Services.Mammotion.MammotionModels;
using Microsoft.Extensions.Options;

namespace HelionPath.Tests.Unit
{
    public class MammotionClientTests
    {
        [Fact]
        public async Task GetMowerAsync_CallsSingularMowerDetailEndpointWithBearerToken()
        {
            var handler = new CapturingHandler(_ => JsonResponse("""
                {
                  "code": 200,
                  "msg": "Success",
                  "msgTitle": "Operation Successful",
                  "data": {
                    "id": "device-123",
                    "name": "Mower",
                    "nickname": "My Mower",
                    "model": "Luba2 AWD 5000",
                    "icon": "https://example/icon.png",
                    "version": "1.0.0.1",
                    "online": 1,
                    "status": "StandBy",
                    "batteryLevel": 100,
                    "chargeStatus": 1,
                    "network": {
                      "usedNetwork": "1",
                      "wifiAvailable": true,
                      "wifiRssi": -46,
                      "cellularAvailable": true,
                      "cellularRssi": -46
                    }
                  },
                  "requestId": "request-1"
                }
                """));
            var client = CreateClient(handler);

            var response = await client.GetMowerAsync("device-123");

            Assert.NotNull(response);
            Assert.Equal("/v1/mower/device-123", handler.Requests.Single().RequestUri!.AbsolutePath);
            Assert.Equal("Bearer", handler.Requests.Single().Headers.Authorization!.Scheme);
            Assert.Equal("token-123", handler.Requests.Single().Headers.Authorization!.Parameter);
            Assert.Equal(DeviceOnlineStatus.Online, response.data.online);
            Assert.Equal(DeviceStatus.StandBy, response.data.status);
            Assert.Equal(DeviceChargeStatus.Charging, response.data.chargeStatus);
            Assert.Equal(DeviceNetworkType.Wifi, response.data.network.usedNetwork);
        }

        [Fact]
        public async Task GetMowerPlanAsync_CallsPlanEndpoint()
        {
            var handler = new CapturingHandler(_ => JsonResponse("""
                {
                  "code": 200,
                  "msg": "Success",
                  "msgTitle": "Operation Successful",
                  "data": [
                    { "taskId": "task-1", "taskName": "Front lawn" }
                  ],
                  "requestId": "request-2"
                }
                """));
            var client = CreateClient(handler);

            var response = await client.GetMowerPlanAsync("device-123");

            Assert.NotNull(response);
            Assert.Equal("/v1/mower/device-123/plan", handler.Requests.Single().RequestUri!.AbsolutePath);
            Assert.Equal("task-1", response.data.Single().taskId);
        }

        [Fact]
        public async Task SendMowerActionAsync_PostsApiActionValue()
        {
            var handler = new CapturingHandler(_ => JsonResponse("""
                {
                  "code": 200,
                  "msg": "Success",
                  "msgTitle": "Operation Successful",
                  "data": {
                    "commandResult": true,
                    "resultMessage": "Accepted"
                  },
                  "requestId": "request-3"
                }
                """));
            var client = CreateClient(handler);

            var response = await client.SendMowerActionAsync(new WorkActionRequest
            {
                deviceId = "device-123",
                action = WorkActionType.CancelReturn
            });

            Assert.NotNull(response);
            Assert.True(response.data.commandResult);
            Assert.Equal(HttpMethod.Post, handler.Requests.Single().Method);
            Assert.Equal("/v1/mower/action", handler.Requests.Single().RequestUri!.AbsolutePath);
            Assert.Contains("\"action\":\"CANCEL_RETURN\"", handler.Bodies.Single());
        }

        [Fact]
        public async Task RefreshTokenGrantWithoutRefreshToken_DoesNotCallMammotionApi()
        {
            var handler = new CapturingHandler(_ => JsonResponse("{}"));
            var tokenClient = new FakeTokenClient();
            var client = CreateClient(handler, tokenClient, new MammotionOptions
            {
                ApiBase = "https://api-open.mammotion.com",
                TokenEndpoint = "https://id.mammotion.com/oauth2/token",
                GrantType = "refresh_token",
                ClientId = "client-id",
                ClientSecret = "client-secret"
            });

            var response = await client.GetMowersAsync();

            Assert.Null(response);
            Assert.Empty(handler.Requests);
            Assert.Equal(0, tokenClient.CallCount);
        }

        private static MammotionClient CreateClient(
            CapturingHandler handler,
            FakeTokenClient? tokenClient = null,
            MammotionOptions? options = null)
        {
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://api-open.mammotion.com")
            };

            return new MammotionClient(
                httpClient,
                tokenClient ?? new FakeTokenClient(new TokenResponse { AccessToken = "token-123", ExpiresIn = 3600 }),
                Options.Create(options ?? new MammotionOptions
                {
                    ApiBase = "https://api-open.mammotion.com",
                    TokenEndpoint = "https://id.mammotion.com/oauth2/token",
                    GrantType = "client_credentials",
                    ClientId = "client-id",
                    ClientSecret = "client-secret"
                }));
        }

        private static HttpResponseMessage JsonResponse(string json)
        {
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }

        private sealed class CapturingHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _responseFactory;

            public CapturingHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
            {
                _responseFactory = responseFactory;
            }

            public List<HttpRequestMessage> Requests { get; } = [];

            public List<string> Bodies { get; } = [];

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Requests.Add(request);
                if (request.Content is not null)
                {
                    Bodies.Add(await request.Content.ReadAsStringAsync(cancellationToken));
                }

                return _responseFactory(request);
            }
        }

        private sealed class FakeTokenClient : IMammotionTokenClient
        {
            private readonly TokenResponse? _token;

            public FakeTokenClient(TokenResponse? token = null)
            {
                _token = token;
            }

            public int CallCount { get; private set; }

            public Task<TokenResponse?> GetTokenAsync(
                string tokenEndpoint,
                IReadOnlyCollection<KeyValuePair<string, string>> form,
                CancellationToken cancellationToken = default)
            {
                CallCount++;
                return Task.FromResult(_token);
            }
        }
    }
}
