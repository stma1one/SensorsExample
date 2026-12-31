using Android.App;
using Android.Content;
using Android.Provider;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;

namespace SensorsExample.Platforms.Android;

/// <summary>
/// עזר ייעודי ל-Android לצילום תמונה ישירות אל <see cref="MediaStore"/> באמצעות <see cref="ContentValues"/>.
/// פותר את שגיאת ה-<c>SecurityException</c> של <c>com.android.camera2</c> מול <c>microsoft.maui.essentials.fileProvider</c>,
/// וגם גורם לתמונה שצולמה להופיע מיד בגלריה הציבורית ובבורר התמונות (<c>PickPhotosAsync</c>).
/// </summary>
public static class AndroidCameraCapture
{
    /// <summary>
    /// קוד הבקשה הייחודי לזיהוי התשובה מאפליקציית המצלמה ב-<c>OnActivityResult</c>.
    /// </summary>
    public const int CameraRequestCode = 9042;

    private static TaskCompletionSource<global::Android.Net.Uri?>? _pendingCapture;
    private static global::Android.Net.Uri? _pendingUri;

    /// <summary>
    /// מבקש הרשאת מצלמה, יוצר רשומה חדשה ב-<see cref="MediaStore"/>, מפעיל את אפליקציית המצלמה,
    /// מסמן את התמונה כמוכנה בגלריה (<c>IsPending = 0</c>), ומחזיר עותק מקומי בתיקיית המטמון לתצוגה מיידית.
    /// </summary>
    /// <returns>נתיב מקומי לקובץ התמונה שצולם, או <c>null</c> אם המשתמש ביטל או לא אושרה הרשאת מצלמה.</returns>
    public static async Task<string?> CaptureToGalleryAndCacheAsync()
    {
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (status != PermissionStatus.Granted)
        {
            throw new PermissionException("הרשאת המצלמה לא אושרה.");
        }

        Activity? activity = Platform.CurrentActivity;
        ContentResolver? resolver = activity?.ContentResolver;
        if (activity == null || resolver == null)
        {
            return null;
        }

        string fileName = $"IMG_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
        var values = new ContentValues();
        values.Put(MediaStore.IMediaColumns.DisplayName, fileName);
        values.Put(MediaStore.IMediaColumns.MimeType, "image/jpeg");

        if (OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            values.Put(MediaStore.IMediaColumns.RelativePath, "Pictures/SensorsExample");
            values.Put(MediaStore.IMediaColumns.IsPending, 1);
        }

        global::Android.Net.Uri? imageUri = resolver.Insert(MediaStore.Images.Media.ExternalContentUri!, values);
        if (imageUri == null)
        {
            return null;
        }

        _pendingUri = imageUri;
        _pendingCapture = new TaskCompletionSource<global::Android.Net.Uri?>();

        try
        {
            var intent = new Intent(MediaStore.ActionImageCapture);
            intent.PutExtra(MediaStore.ExtraOutput, imageUri);
            intent.AddFlags(ActivityFlags.GrantReadUriPermission | ActivityFlags.GrantWriteUriPermission);
            intent.ClipData = ClipData.NewRawUri("Photo", imageUri);

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
#pragma warning disable CS0618
                activity.StartActivityForResult(intent, CameraRequestCode);
#pragma warning restore CS0618
            });

            global::Android.Net.Uri? resultUri = await _pendingCapture.Task;
            if (resultUri == null)
            {
                return null;
            }

            if (OperatingSystem.IsAndroidVersionAtLeast(29))
            {
                using var updateValues = new ContentValues();
                updateValues.Put(MediaStore.IMediaColumns.IsPending, 0);
                resolver.Update(resultUri, updateValues, null, null);
            }

            string localCachePath = Path.Combine(FileSystem.Current.CacheDirectory, fileName);
            using Stream? inputStream = resolver.OpenInputStream(resultUri);
            if (inputStream == null)
            {
                return null;
            }

            using FileStream localStream = File.Create(localCachePath);
            await inputStream.CopyToAsync(localStream);

            return localCachePath;
        }
        catch
        {
            TryDeletePendingUri(resolver, imageUri);
            throw;
        }
        finally
        {
            _pendingUri = null;
            _pendingCapture = null;
        }
    }

    /// <summary>
    /// מעביר את תוצאת הפעלת המצלמה מתוך <c>MainActivity.OnActivityResult</c> אל המשימה הממתינה.
    /// </summary>
    /// <param name="requestCode">קוד הבקשה שהוחזר מ-Android.</param>
    /// <param name="resultCode">קוד התוצאה (<see cref="Result.Ok"/> או ביטול).</param>
    /// <param name="resolver"><see cref="ContentResolver"/> לניקוי רשומה ריקה אם הצילום בוטל.</param>
    /// <returns><c>true</c> אם התוצאה טופלה על-ידי מחלקה זו; אחרת <c>false</c>.</returns>
    public static bool HandleActivityResult(int requestCode, Result resultCode, ContentResolver? resolver)
    {
        if (requestCode != CameraRequestCode)
        {
            return false;
        }

        global::Android.Net.Uri? uri = _pendingUri;
        TaskCompletionSource<global::Android.Net.Uri?>? tcs = _pendingCapture;
        if (tcs == null)
        {
            return false;
        }

        if (resultCode == Result.Ok && uri != null)
        {
            tcs.TrySetResult(uri);
        }
        else
        {
            if (resolver != null && uri != null)
            {
                TryDeletePendingUri(resolver, uri);
            }

            tcs.TrySetResult(null);
        }

        return true;
    }

    /// <summary>
    /// מוחק רשומת <see cref="MediaStore"/> ריקה במקרה שהמשתמש ביטל את הצילום או שהפעולה נכשלה.
    /// </summary>
    private static void TryDeletePendingUri(ContentResolver resolver, global::Android.Net.Uri uri)
    {
        try
        {
            resolver.Delete(uri, null, null);
        }
        catch
        {
            // מתעלמים משגיאת ניקוי משנית כדי לא להסתיר את הסיבה המקורית
        }
    }
}

