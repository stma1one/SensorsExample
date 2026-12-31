using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;

namespace SensorsExample.Services;

/// <summary>
/// שירות המדיה האחראי על צילום ובחירת תמונות באמצעות <see cref="MediaPicker"/> ו-<see cref="FileSystem"/>.
/// שומר תמונות מצולמות ונבחרות בתיקיית המטמון הפרטית (<see cref="FileSystem.CacheDirectory"/>) של האפליקציה.
/// </summary>
/// <remarks>
/// הפעולות מסומנות כ-<c>virtual</c> כדי לאפשר בדיקות יחידה עם מחלקת דמה (Fake)
/// ללא צורך ביצירת ממשק נפרד (<c>Header Interface</c>) עבור מימוש יחיד.
/// <para>
/// לתשומת לב: תיקיית <see cref="FileSystem.CacheDirectory"/> היא פרטית לאפליקציה (sandboxed),
/// ואינה נסרקת על-ידי ה-MediaStore של Android. לכן תמונות שצולמו ונשמרו רק בה לא יופיעו
/// בבורר התמונות הציבורי (<c>PickPhotosAsync</c>) אלא אם נשמרות גם ל-MediaStore הציבורי.
/// </para>
/// </remarks>
public class MediaPickerService
{
    /// <summary>
    /// מציין האם המכשיר תומך בצילום תמונה באמצעות המצלמה.
    /// </summary>
    public virtual bool IsCaptureSupported => MediaPicker.Default.IsCaptureSupported;

    /// <summary>
    /// מפעיל את המצלמה, שומר את התמונה שצולמה בתיקיית המטמון המקומית של האפליקציה, ומחזיר את הנתיב אליה.
    /// </summary>
    /// <returns>נתיב מקומי לקובץ התמונה, או <c>null</c> אם המשתמש ביטל את הצילום.</returns>
    public virtual async Task<string?> CapturePhotoAsync()
    {
#if ANDROID
        return await SensorsExample.Platforms.Android.AndroidCameraCapture.CaptureToGalleryAndCacheAsync();
#else
        if (!IsCaptureSupported)
        {
            return null;
        }

        FileResult? photo = await MediaPicker.Default.CapturePhotoAsync();
        if (photo == null)
        {
            return null;
        }

        return await SaveFileToCacheAsync(photo);
#endif
    }

    /// <summary>
    /// פותח את בורר התמונות (Photo Picker) של המכשיר, מעתיק את התמונה שנבחרה לתיקיית המטמון, ומחזיר את הנתיב אליה.
    /// </summary>
    /// <returns>נתיב מקומי לקובץ התמונה, או <c>null</c> אם המשתמש ביטל או לא נבחרה תמונה.</returns>
    public virtual async Task<string?> PickPhotoAsync()
    {
        var files = await MediaPicker.Default.PickPhotosAsync();
        if (files == null || files.Count == 0)
        {
            return null;
        }

        return await SaveFileToCacheAsync(files[0]);
    }

    /// <summary>
    /// מעתיק קובץ תמונה שנבחר או צולם לתיקיית המטמון המקומית תוך יצירה נקייה (<see cref="File.Create(string)"/>).
    /// </summary>
    /// <param name="file">אובייקט תוצאת הקובץ שהוחזר מ-<see cref="MediaPicker"/>.</param>
    /// <returns>הנתיב המלא לקובץ המקומי שנוצר בתיקיית המטמון.</returns>
    private static async Task<string> SaveFileToCacheAsync(FileResult file)
    {
        string safeFileName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(safeFileName))
        {
            safeFileName = $"photo_{Guid.NewGuid():N}.jpg";
        }

        string localFilePath = Path.Combine(FileSystem.Current.CacheDirectory, safeFileName);

        using Stream sourceStream = await file.OpenReadAsync();
        using FileStream localFileStream = File.Create(localFilePath);
        await sourceStream.CopyToAsync(localFileStream);

        return localFilePath;
    }
}
