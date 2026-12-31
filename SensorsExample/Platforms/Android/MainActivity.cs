using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using SensorsExample.Platforms.Android;

namespace SensorsExample;

/// <summary>
/// הפעילות הראשית (Activity) של האפליקציה ב-Android.
/// מעבירה את תוצאת הצילום מאפליקציית המצלמה אל <see cref="AndroidCameraCapture"/>.
/// </summary>
[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    /// <summary>
    /// מטפל בתוצאות של <c>Activity</c> חיצוניים (כגון אפליקציית המצלמה) ומעביר את קוד התוצאה לטיפול ב-<see cref="AndroidCameraCapture"/>.
    /// </summary>
    /// <param name="requestCode">קוד הבקשה שנשלח.</param>
    /// <param name="resultCode">תוצאת הפעולה (<see cref="Result.Ok"/> או ביטול).</param>
    /// <param name="data">נתוני ה-<see cref="Intent"/> שהוחזרו.</param>
    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        if (AndroidCameraCapture.HandleActivityResult(requestCode, resultCode, ContentResolver))
        {
            return;
        }

        base.OnActivityResult(requestCode, resultCode, data);
    }
}
