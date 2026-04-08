#if ANDROID
using Android.App;
using Android.Content;
using AndroidX.Core.App;
#endif

namespace ServiceTrack.Services;

public static class NotificationService
{
    public static void Show(string title, string message)
    {
#if ANDROID
        var context = Android.App.Application.Context;

        var intent = new Intent(context, typeof(MainActivity));
        intent.AddFlags(ActivityFlags.ClearTop | ActivityFlags.SingleTop);

        var pendingIntent = PendingIntent.GetActivity(
            context,
            0,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

        var builder = new NotificationCompat.Builder(context, "servicetrack")
            .SetContentTitle(title)
            .SetContentText(message)
            .SetSmallIcon(Android.Resource.Drawable.IcDialogInfo) // 🔥 TEMP SAFE ICON
            .SetAutoCancel(false)
            .SetPriority((int)NotificationPriority.Default)
            .SetContentIntent(pendingIntent);

        NotificationManagerCompat.From(context)
            .Notify((int)DateTimeOffset.UtcNow.ToUnixTimeSeconds(), builder.Build());
#endif
    }
}
