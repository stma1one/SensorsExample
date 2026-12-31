namespace SensorsExample;

/// <summary>
/// מחלקת האפליקציה הראשית האחראית על אתחול משאבים ויצירת החלון הראשי (<see cref="AppShell"/>).
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// בונה מופע חדש של <see cref="App"/> ומטעין את משאבי ה-XAML הגלובליים.
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    /// <summary>
    /// יוצר את החלון הראשי של האפליקציה ומגדיר את <see cref="AppShell"/> כשורש הניווט.
    /// </summary>
    /// <param name="activationState">מצב ההפעלה הנוכחי של האפליקציה.</param>
    /// <returns>החלון הראשי (<see cref="Window"/>).</returns>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
