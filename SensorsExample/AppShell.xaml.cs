namespace SensorsExample;

/// <summary>
/// מעטפת הניווט הראשית (Shell) של האפליקציה.
/// מגדירה את נתיב ההתחלה אל <c>ProfilePage</c>, שמוזרק אוטומטית מה-DI Container דרך <c>DataTemplate</c>.
/// </summary>
public partial class AppShell : Shell
{
    /// <summary>
    /// בונה מופע חדש של <see cref="AppShell"/> ומטעין את הגדרות הניווט מקובץ ה-XAML.
    /// </summary>
    public AppShell()
    {
        InitializeComponent();
    }
}
