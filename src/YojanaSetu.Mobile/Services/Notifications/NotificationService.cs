using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Models.Api;
using YojanaSetu.Mobile.Services.Api;

namespace YojanaSetu.Mobile.Services.Notifications;

public sealed class NotificationService : INotificationService
{
        private readonly ISchemeService _schemeService;

        public NotificationService(ISchemeService schemeService)
        {
                _schemeService = schemeService;
        }

    public Task InitializeAsync()
    {
#if ANDROID
        Platforms.Android.AndroidNotificationInitializer.CreateChannel();
#endif
        return Task.CompletedTask;
    }

    public Task<string?> GetDeviceTokenAsync()
    {
#if ANDROID
                return Task.FromResult<string?>(Platforms.Android.FirebaseMessagingService.LastKnownToken
                        ?? Preferences.Default.Get(CacheConstants.LastKnownDeviceTokenKey, string.Empty));
#else
        return Task.FromResult<string?>(null);
#endif
    }

        public async Task SyncDeviceTokenAsync(CancellationToken cancellationToken = default)
        {
                var token = await GetDeviceTokenAsync();
                if (string.IsNullOrWhiteSpace(token))
                {
                        return;
                }

                var userIdValue = Preferences.Default.Get(CacheConstants.ActiveUserIdKey, string.Empty);
                if (!Guid.TryParse(userIdValue, out var userId) || userId == Guid.Empty)
                {
                        return;
                }

                var lastSyncedToken = Preferences.Default.Get(CacheConstants.LastSyncedDeviceTokenKey, string.Empty);
                if (string.Equals(lastSyncedToken, token, StringComparison.Ordinal))
                {
                        return;
                }

                var platform = DeviceInfo.Current.Platform.ToString();
                await _schemeService.RegisterDeviceTokenAsync(new RegisterDeviceTokenRequest
                {
                        UserId = userId,
                        Token = token,
                        Platform = platform
                }, cancellationToken);

                Preferences.Default.Set(CacheConstants.LastSyncedDeviceTokenKey, token);
        }
}
