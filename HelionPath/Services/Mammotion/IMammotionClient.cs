namespace HelionPath.Services.Mammotion
{
    public interface IMammotionClient
    {
        Task<MammotionModels.MowersResponse?> GetMowersAsync(CancellationToken cancellationToken = default);
        Task<MammotionModels.MowerResponse?> GetMowerAsync(string deviceId, CancellationToken cancellationToken = default);
        Task<MammotionModels.WorkTasksResponse?> GetMowerPlanAsync(string deviceId, CancellationToken cancellationToken = default);
        Task<MammotionModels.WorkActionResponse?> SendMowerActionAsync(MammotionModels.WorkActionRequest request, CancellationToken cancellationToken = default);
    }
}
