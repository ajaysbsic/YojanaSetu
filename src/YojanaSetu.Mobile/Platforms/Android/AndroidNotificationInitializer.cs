using Android.App;
using Android.OS;

namespace YojanaSetu.Mobile.Platforms.Android;

public static class AndroidNotificationInitializer
{
    public const string ChannelId = "yojanasetu_updates";

    public static void CreateChannel()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O)
        {
            return;
        }

#pragma warning disable CA1416
        var channel = new NotificationChannel(
            ChannelId,
            "Yojana Updates",
            NotificationImportance.Default)
        {
            Description = "Notifications for new government schemes"
        };

        var notificationManager = (NotificationManager?)Platform.AppContext.GetSystemService(global::Android.Content.Context.NotificationService);
        notificationManager?.CreateNotificationChannel(channel);
#pragma warning restore CA1416
    }
}
