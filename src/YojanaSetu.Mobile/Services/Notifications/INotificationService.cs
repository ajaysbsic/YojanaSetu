namespace YojanaSetu.Mobile.Services.Notifications;

public interface INotificationService
{
    Task InitializeAsync();
    Task<string?> GetDeviceTokenAsync();
    Task SyncDeviceTokenAsync(CancellationToken cancellationToken = default);
}
