namespace SensorsExample.Services;

/// <summary>
/// ממשק לשירות בחירת תמונות וצילום באמצעות המצלמה ומערכת הקבצים של המכשיר.
/// מאפשר הפרדת שכבות (MVVM) ובדיקות יחידה ללא תלות ב-<c>MediaPicker.Default</c>.
/// </summary>
public interface IMediaPickerService
{
    /// <summary>
    /// מציין האם המכשיר תומך בצילום תמונה באמצעות המצלמה.
    /// </summary>
    bool IsCaptureSupported { get; }

    /// <summary>
    /// מפעיל את המצלמה, שומר את התמונה שצולמה בתיקיית המטמון המקומית של האפליקציה, ומחזיר את הנתיב אליה.
    /// </summary>
    /// <returns>נתיב מקומי לקובץ התמונה, או <c>null</c> אם המשתמש ביטל את הצילום.</returns>
    Task<string?> CapturePhotoAsync();

    /// <summary>
    /// פותח את בורר התמונות (Photo Picker) של המכשיר, מעתיק את התמונה שנבחרה לתיקיית המטמון, ומחזיר את הנתיב אליה.
    /// </summary>
    /// <returns>נתיב מקומי לקובץ התמונה, או <c>null</c> אם המשתמש ביטל או לא נבחרה תמונה.</returns>
    Task<string?> PickPhotoAsync();
}

