using HelionPath.Controllers;
using HelionPath.Services.Mammotion;
using HelionPath.Services.Mammotion.MammotionModels;
using Microsoft.AspNetCore.Mvc;

namespace HelionPath.Tests.Integration
{
    public class MammotionControllerTests
    {
        [Fact]
        public async Task GetMowers_ReturnsOkWithClientPayload()
        {
            var controller = new MammotionController(new FakeMammotionClient
            {
                Mowers = new MowersResponse(
                    200,
                    "Success",
                    "Operation Successful",
                    [new DeviceInfo("device-1", "Mower", "My mower", "Luba2 AWD 5000", "https://example/icon.png", DeviceOnlineStatus.Online)],
                    "request-1")
            });

            var result = await controller.GetMowers();

            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<MowersResponse>(ok.Value);
            Assert.Equal("device-1", response.data.Single().id);
        }

        [Fact]
        public async Task GetMowerPlan_ReturnsBadGatewayWhenClientReturnsNull()
        {
            var controller = new MammotionController(new FakeMammotionClient());

            var result = await controller.GetMowerPlan("device-1");

            var status = Assert.IsType<StatusCodeResult>(result);
            Assert.Equal(502, status.StatusCode);
        }

        [Fact]
        public async Task SendMowerAction_ForwardsRequestToClient()
        {
            var fakeClient = new FakeMammotionClient
            {
                ActionResponse = new WorkActionResponse(
                    200,
                    "Success",
                    "Operation Successful",
                    new WorkAction(true, "Accepted"),
                    "request-2")
            };
            var controller = new MammotionController(fakeClient);
            var request = new WorkActionRequest
            {
                deviceId = "device-1",
                action = WorkActionType.Return
            };

            var result = await controller.SendMowerAction(request);

            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<WorkActionResponse>(ok.Value);
            Assert.True(response.data.commandResult);
            Assert.Same(request, fakeClient.LastActionRequest);
        }

        private sealed class FakeMammotionClient : IMammotionClient
        {
            public MowersResponse? Mowers { get; init; }

            public WorkActionResponse? ActionResponse { get; init; }

            public WorkActionRequest? LastActionRequest { get; private set; }

            public Task<MowersResponse?> GetMowersAsync(CancellationToken cancellationToken = default)
            {
                return Task.FromResult(Mowers);
            }

            public Task<MowerResponse?> GetMowerAsync(string deviceId, CancellationToken cancellationToken = default)
            {
                return Task.FromResult<MowerResponse?>(null);
            }

            public Task<WorkTasksResponse?> GetMowerPlanAsync(string deviceId, CancellationToken cancellationToken = default)
            {
                return Task.FromResult<WorkTasksResponse?>(null);
            }

            public Task<WorkActionResponse?> SendMowerActionAsync(WorkActionRequest request, CancellationToken cancellationToken = default)
            {
                LastActionRequest = request;
                return Task.FromResult(ActionResponse);
            }
        }
    }
}
