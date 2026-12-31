using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SensorsExample.ViewModels;

/// <summary>
/// מחלקת בסיס לכל ה-ViewModels באפליקציה.
/// מממשת את <see cref="INotifyPropertyChanged"/> בגישה ידנית וברורה (Vanilla C# MVVM)
/// כדי להודיע לממשק המשתמש (View) כאשר ערכי תכונות משתנים.
/// </summary>
public class BaseViewModel : INotifyPropertyChanged
{
    /// <summary>
    /// אירוע המופעל בכל פעם שערך של תכונה מקושרת (Data Binding) משתנה.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// מפעיל את האירוע <see cref="PropertyChanged"/> עבור התכונה שהשתנתה.
    /// </summary>
    /// <param name="propertyName">שם התכונה שהשתנתה (ממולא אוטומטית על-ידי <see cref="CallerMemberNameAttribute"/>).</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
