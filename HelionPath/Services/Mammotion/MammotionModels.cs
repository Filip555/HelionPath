using System.Text.Json;
using System.Text.Json.Serialization;

namespace HelionPath.Services.Mammotion.MammotionModels
{
    public enum DeviceOnlineStatus
    {
        Offline = 0,
        Online = 1
    }

    public enum DeviceChargeStatus
    {
        NotCharging = 0,
        Charging = 1
    }

    public enum DeviceNetworkType
    {
        Wifi = 1,
        Cellular = 2
    }

    [JsonConverter(typeof(WorkActionTypeJsonConverter))]
    public enum WorkActionType
    {
        /// <summary>
        /// Start mowing immediately. The mower will start working.
        /// </summary>
        Start,

        /// <summary>
        /// Pause the current mowing operation. Can be resumed later.
        /// </summary>
        Pause,

        /// <summary>
        /// Resume mowing from a paused state.
        /// </summary>
        Resume,

        /// <summary>
        /// Stop the mower immediately and terminate the current task.
        /// </summary>
        Stop,

        /// <summary>
        /// Return to the charging dock.
        /// </summary>
        Return,

        /// <summary>
        /// Cancel the ongoing return-to-dock command.
        /// </summary>
        CancelReturn
    }

    [JsonConverter(typeof(JsonStringEnumConverter<DeviceStatus>))]
    public enum DeviceStatus
    {
        StandBy,
        Standby,
        Working,
        Paused,
        Mapping,
        Updating,
        Offline,
        Returning,
        Abnormal
    }

    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        [JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }
    }

    public class TokenApiResponse
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("msg")]
        public string? Message { get; set; }

        [JsonPropertyName("msgTitle")]
        public string? MessageTitle { get; set; }

        [JsonPropertyName("data")]
        public TokenResponse? Data { get; set; }
    }

    public record DeviceInfo(
        string id,
        string name,
        string nickname,
        string model,
        string icon,
        DeviceOnlineStatus online);

    public record MowersResponse(int code, string msg, string msgTitle, List<DeviceInfo> data, string requestId);

    public record MowerNetworkInfo(
        [property: JsonConverter(typeof(DeviceNetworkTypeJsonConverter))]
        DeviceNetworkType usedNetwork,
        bool wifiAvailable,
        int wifiRssi,
        bool cellularAvailable,
        int cellularRssi);

    public record MowerDetails(
        string id,
        string name,
        string nickname,
        string model,
        string icon,
        string version,
        DeviceOnlineStatus online,
        DeviceStatus status,
        int batteryLevel,
        DeviceChargeStatus chargeStatus,
        MowerNetworkInfo network);

    public record MowerResponse(int code, string msg, string msgTitle, MowerDetails data, string requestId);

    public record WorkTask(string taskId, string taskName);

    public record WorkTasksResponse(int code, string msg, string msgTitle, List<WorkTask> data, string requestId);

    public class WorkActionParamOptions
    {
        /// <summary>
        /// Task name. Required when action is START.
        /// </summary>
        public string? taskName { get; set; }
    }

    public class WorkActionRequest
    {
        /// <summary>
        /// Device identifier.
        /// </summary>
        public string deviceId { get; set; } = string.Empty;

        /// <summary>
        /// Available device actions:
        /// START - Start mowing immediately. The mower will start working.
        /// PAUSE - Pause the current mowing operation. Can be resumed later.
        /// RESUME - Resume mowing from a paused state.
        /// STOP - Stop the mower immediately and terminate the current task.
        /// RETURN - Return to the charging dock.
        /// CANCEL_RETURN - Cancel the ongoing return-to-dock command.
        /// </summary>
        public WorkActionType action { get; set; }

        /// <summary>
        /// Available parameters for device actions. taskName is required when action is START.
        /// </summary>
        public WorkActionParamOptions? @params { get; set; }
    }

    public record WorkAction(bool commandResult, string resultMessage);

    public record WorkActionResponse(int code, string msg, string msgTitle, WorkAction data, string requestId);

    public class DeviceNetworkTypeJsonConverter : JsonConverter<DeviceNetworkType>
    {
        public override DeviceNetworkType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.TokenType switch
            {
                JsonTokenType.String => reader.GetString(),
                JsonTokenType.Number => reader.GetInt32().ToString(),
                _ => throw new JsonException("Invalid device network type.")
            };

            return value switch
            {
                "1" => DeviceNetworkType.Wifi,
                "2" => DeviceNetworkType.Cellular,
                _ => throw new JsonException($"Unknown device network type '{value}'.")
            };
        }

        public override void Write(Utf8JsonWriter writer, DeviceNetworkType value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(((int)value).ToString());
        }
    }

    public class WorkActionTypeJsonConverter : JsonConverter<WorkActionType>
    {
        public override WorkActionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();
            return value switch
            {
                "START" => WorkActionType.Start,
                "PAUSE" => WorkActionType.Pause,
                "RESUME" => WorkActionType.Resume,
                "STOP" => WorkActionType.Stop,
                "RETURN" => WorkActionType.Return,
                "CANCEL_RETURN" => WorkActionType.CancelReturn,
                _ => throw new JsonException($"Unknown mower action '{value}'.")
            };
        }

        public override void Write(Utf8JsonWriter writer, WorkActionType value, JsonSerializerOptions options)
        {
            var serializedValue = value switch
            {
                WorkActionType.Start => "START",
                WorkActionType.Pause => "PAUSE",
                WorkActionType.Resume => "RESUME",
                WorkActionType.Stop => "STOP",
                WorkActionType.Return => "RETURN",
                WorkActionType.CancelReturn => "CANCEL_RETURN",
                _ => throw new JsonException($"Unknown mower action '{value}'.")
            };

            writer.WriteStringValue(serializedValue);
        }
    }
}
