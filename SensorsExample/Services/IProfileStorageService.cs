namespace SensorsExample.Services;

/// <summary>
/// ממשק לשירות שמירת נתוני פרופיל המשתמש באחסון המקומי של המכשיר.
/// מפריד בין מידע לא-רגיש (Preferences) למידע רגיש ומוצפן (SecureStorage)
/// ומאפשר הזרקת תלויות (DI) ובדיקות יחידה (Unit Tests) ללא תלות בפלטפורמה.
/// </summary>
public interface IProfileStorageService
{
    /// <summary>
    /// שומר את מזהה הפרופיל באחסון העדפות פשוט (Preferences).
    /// </summary>
    /// <param name="profileId">מזהה המשתמש לשמירה.</param>
    void SaveProfileId(int profileId);

    /// <summary>
    /// קורא את מזהה הפרופיל השמור מתוך Preferences.
    /// </summary>
    /// <returns>מזהה הפרופיל השמור, או 0 אם טרם נשמר ערך.</returns>
    int GetProfileId();

    /// <summary>
    /// שומר את סיסמת המשתמש בצורה מוצפנת ומאובטחת ב-SecureStorage.
    /// </summary>
    /// <param name="password">סיסמת המשתמש לשמירה.</param>
    /// <returns>משימה אסינכרונית המסתיימת עם השלמת השמירה.</returns>
    Task SavePasswordAsync(string password);

    /// <summary>
    /// קורא את סיסמת המשתמש המוצפנת מתוך SecureStorage.
    /// </summary>
    /// <returns>הסיסמה השמורה, או <c>null</c> אם לא קיימת.</returns>
    Task<string?> GetPasswordAsync();
}

