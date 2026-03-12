using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using Microsoft.Maui.Storage;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Platforms.Android;

namespace YojanaSetu.Mobile.Platforms.Android;

[Service(Exported = false)]
[IntentFilter(["com.google.firebase.MESSAGING_EVENT"])]
public class FirebaseMessagingService : Service
{
    public static string? LastKnownToken { get; private set; }

    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        var token = intent?.GetStringExtra("token");
        if (!string.IsNullOrWhiteSpace(token))
        {
            LastKnownToken = token;
            Preferences.Default.Set(CacheConstants.LastKnownDeviceTokenKey, token);
        }

        var builder = new NotificationCompat.Builder(this, AndroidNotificationInitializer.ChannelId);
        builder.SetContentTitle("YojanaSetu");
        builder.SetContentText("New scheme update received");
        builder.SetSmallIcon(Resource.Mipmap.appicon);
        builder.SetAutoCancel(true);
        builder.SetPriority((int)NotificationPriority.Default);

        var notification = builder.Build();
        var manager = NotificationManagerCompat.From(this);
        manager?.Notify(1001, notification);

        return StartCommandResult.Sticky;
    }
}
