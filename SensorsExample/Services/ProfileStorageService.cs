using Microsoft.Maui.Storage;

namespace SensorsExample.Services;

/// <summary>
/// שירות שמירת נתוני פרופיל המשתמש באחסון המקומי של המכשיר.
/// מפריד בין מידע לא-רגיש (<see cref="Preferences"/>) למידע רגיש ומוצפן (<see cref="SecureStorage"/>).
/// </summary>
/// <remarks>
/// הפעולות מסומנות כ-<c>virtual</c> כדי לאפשר בדיקות יחידה עם מחלקת דמה (Fake)
/// ללא צורך ביצירת ממשק נפרד (<c>Header Interface</c>) עבור מימוש יחיד.
/// </remarks>
public class ProfileStorageService
{
    private const string ProfileIdKey = "ProfileId";
    private const string PasswordKey = "Password";

    /// <summary>
    /// שומר את מזהה הפרופיל באחסון העדפות פשוט (<see cref="Preferences"/>).
    /// </summary>
    /// <param name="profileId">מזהה המשתמש לשמירה.</param>
    public virtual void SaveProfileId(int profileId)
    {
        Preferences.Default.Set(ProfileIdKey, profileId);
    }

    /// <summary>
    /// קורא את מזהה הפרופיל השמור מתוך <see cref="Preferences"/>.
    /// </summary>
    /// <returns>מזהה הפרופיל השמור, או 0 אם טרם נשמר ערך.</returns>
    public virtual int GetProfileId()
    {
        return Preferences.Default.Get(ProfileIdKey, 0);
    }

    /// <summary>
    /// שומר את סיסמת המשתמש בצורה מוצפנת ומאובטחת ב-<see cref="SecureStorage"/>.
    /// אם המחרוזת ריקה, המפתח מוסר בצורה נקייה.
    /// </summary>
    /// <param name="password">סיסמת המשתמש לשמירה.</param>
    /// <returns>משימה אסינכרונית המסתיימת עם השלמת השמירה.</returns>
    public virtual async Task SavePasswordAsync(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            SecureStorage.Default.Remove(PasswordKey);
            return;
        }

        await SecureStorage.Default.SetAsync(PasswordKey, password);
    }

    /// <summary>
    /// קורא את סיסמת המשתמש המוצפנת מתוך <see cref="SecureStorage"/>.
    /// </summary>
    /// <returns>הסיסמה השמורה, או <c>null</c> אם לא קיימת.</returns>
    public virtual async Task<string?> GetPasswordAsync()
    {
        return await SecureStorage.Default.GetAsync(PasswordKey);
    }
}
