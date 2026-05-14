using System.Text.Json;
using HelionPath.Services.Mammotion.MammotionModels;

namespace HelionPath.Tests.Unit
{
    public class MammotionJsonConverterTests
    {
        [Theory]
        [InlineData("\"1\"", DeviceNetworkType.Wifi)]
        [InlineData("\"2\"", DeviceNetworkType.Cellular)]
        [InlineData("1", DeviceNetworkType.Wifi)]
        [InlineData("2", DeviceNetworkType.Cellular)]
        public void DeviceNetworkTypeConverter_ReadsStringAndNumberValues(string json, DeviceNetworkType expected)
        {
            var actual = JsonSerializer.Deserialize<DeviceNetworkType>(json, JsonOptions());

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DeviceNetworkTypeConverter_WritesApiStringValue()
        {
            var json = JsonSerializer.Serialize(DeviceNetworkType.Cellular, JsonOptions());

            Assert.Equal("\"2\"", json);
        }

        [Theory]
        [InlineData("\"START\"", WorkActionType.Start)]
        [InlineData("\"PAUSE\"", WorkActionType.Pause)]
        [InlineData("\"RESUME\"", WorkActionType.Resume)]
        [InlineData("\"STOP\"", WorkActionType.Stop)]
        [InlineData("\"RETURN\"", WorkActionType.Return)]
        [InlineData("\"CANCEL_RETURN\"", WorkActionType.CancelReturn)]
        public void WorkActionTypeConverter_ReadsApiValues(string json, WorkActionType expected)
        {
            var actual = JsonSerializer.Deserialize<WorkActionType>(json, JsonOptions());

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void WorkActionTypeConverter_WritesCancelReturnAsApiValue()
        {
            var json = JsonSerializer.Serialize(WorkActionType.CancelReturn, JsonOptions());

            Assert.Equal("\"CANCEL_RETURN\"", json);
        }

        private static JsonSerializerOptions JsonOptions()
        {
            var options = new JsonSerializerOptions();
            options.Converters.Add(new DeviceNetworkTypeJsonConverter());
            options.Converters.Add(new WorkActionTypeJsonConverter());
            return options;
        }
    }
}
