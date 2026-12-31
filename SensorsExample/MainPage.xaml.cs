namespace SensorsExample;

/// <summary>
/// דף ברירת המחדל שנוצר מתבנית הפרויקט (שמור לצורך הדגמה ראשונית; מסך הפתיחה בפועל הוא <c>ProfilePage</c>).
/// </summary>
public partial class MainPage : ContentPage
{
    private int _count;

    /// <summary>
    /// בונה מופע חדש של <see cref="MainPage"/>.
    /// </summary>
    public MainPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// מעדכן את מונה הלחיצות ומכריז על השינוי לקורא מסך (Accessibility).
    /// </summary>
    /// <param name="sender">הכפתור שנלחץ.</param>
    /// <param name="e">נתוני אירוע הלחיצה.</param>
    private void OnCounterClicked(object? sender, EventArgs e)
    {
        _count++;

        if (_count == 1)
            CounterBtn.Text = $"Clicked {_count} time";
        else
            CounterBtn.Text = $"Clicked {_count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
}
