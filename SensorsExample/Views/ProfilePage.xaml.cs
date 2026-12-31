using SensorsExample.ViewModels;

namespace SensorsExample.Views;

/// <summary>
/// מסך פרופיל המשתמש. מקבל את <see cref="ProfilePageViewModel"/> באמצעות הזרקת תלויות (DI)
/// בבנאי, ללא יצירה ישירה של ה-ViewModel עם <c>new</c>.
/// טעינת הנתונים השמורים מבוצעת במפורש בלחיצת המשתמש על כפתור הטעינה (<c>LoadCredentialsCommand</c>).
/// </summary>
public partial class ProfilePage : ContentPage
{
    /// <summary>
    /// בונה מופע של <see cref="ProfilePage"/> ומקשר את ה-<see cref="ProfilePageViewModel"/> המוזרק כ-BindingContext.
    /// </summary>
    /// <param name="viewModel">ה-ViewModel של מסך הפרופיל, מסופק אוטומטית על-ידי ה-DI Container.</param>
    public ProfilePage(ProfilePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}