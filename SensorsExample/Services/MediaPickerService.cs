using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;

namespace SensorsExample.Services;

/// <summary>
/// מימוש שירות המדיה באמצעות <see cref="MediaPicker"/> ו-<see cref="FileSystem"/>.
/// שומר תמונות מצולמות ונבחרות בתיקיית המטמון הפרטית (<see cref="FileSystem.CacheDirectory"/>) של האפליקציה.
/// </summary>
/// <remarks>
/// לתשומת לב: תיקיית <see cref="FileSystem.CacheDirectory"/> היא פרטית לאפליקציה (sandboxed),
/// ואינה נסרקת על-ידי ה-MediaStore של Android. לכן תמונות שצולמו ונשמרו רק בה לא יופיעו
/// בבורר התמונות הציבורי (<c>PickPhotosAsync</c>) אלא אם נשמרות גם ל-MediaStore הציבורי.
/// </remarks>
public class MediaPickerService : IMediaPickerService
{
    /// <inheritdoc />
    public bool IsCaptureSupported => MediaPicker.Default.IsCaptureSupported;

    /// <inheritdoc />
    public async Task<string?> CapturePhotoAsync()
    {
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
    }

    /// <inheritdoc />
    public async Task<string?> PickPhotoAsync()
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

