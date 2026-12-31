namespace SensorsExample.Models;

/// <summary>
/// מודל הנתונים (Model) המייצג פרופיל משתמש באפליקציה.
/// </summary>
public class Profile
{
    /// <summary>
    /// מזהה ייחודי של המשתמש (נשמר ב-Preferences כמידע לא-רגיש).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// שם המשתמש המלא.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// כתובת הדואר האלקטרוני של המשתמש.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// סיסמת המשתמש (נשמרת בצורה מוצפנת ב-SecureStorage בלבד, ולא ב-Preferences).
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// תיאור קצר (ביוגרפיה) על המשתמש.
    /// </summary>
    public string Bio { get; set; } = string.Empty;

    /// <summary>
    /// נתיב מקומי או כתובת URL לתמונת הפרופיל של המשתמש.
    /// </summary>
    public string ProfileImageUrl { get; set; } = string.Empty;
}
