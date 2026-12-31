using Microsoft.Extensions.Logging;
using SensorsExample.Services;
using SensorsExample.ViewModels;
using SensorsExample.Views;

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif

namespace SensorsExample;

/// <summary>
/// נקודת הכניסה המרכזית להקמת אפליקציית .NET MAUI והגדרת ה-DI Container, הפונטים והלוגים.
/// כוללת מתודות הרחבה (<c>RegisterServices</c>, <c>RegisterViewModels</c>, <c>RegisterViews</c>)
/// לארגון נקי של רישום התלויות בהתאם לכללי ארכיטקטורת MVVM ודרישות הבגרות.
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// יוצר ומגדיר את מופע ה-<see cref="MauiApp"/> כולל רישום שירותים, ViewModels ו-Views.
    /// </summary>
    /// <returns>אובייקט <see cref="MauiApp"/> מוכן להרצה.</returns>
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .RegisterServices()
            .RegisterViewModels()
            .RegisterViews();

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
        builder.AddMauiDevFlowAgent();
#endif
        return builder.Build();
    }

    /// <summary>
    /// רושם את כל השירותים (Services) של האפליקציה ב-DI Container כ-Singleton.
    /// </summary>
    /// <param name="builder">בונה האפליקציה של .NET MAUI.</param>
    /// <returns>אותו <see cref="MauiAppBuilder"/> לשרשור קריאות (Fluent API).</returns>
    public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
    {
        builder.Services.AddSingleton<IProfileStorageService, ProfileStorageService>();
        builder.Services.AddSingleton<IMediaPickerService, MediaPickerService>();
        return builder;
    }

    /// <summary>
    /// רושם את כל ה-ViewModels של האפליקציה ב-DI Container כ-Transient.
    /// </summary>
    /// <param name="builder">בונה האפליקציה של .NET MAUI.</param>
    /// <returns>אותו <see cref="MauiAppBuilder"/> לשרשור קריאות (Fluent API).</returns>
    public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<ProfilePageViewModel>();
        return builder;
    }

    /// <summary>
    /// רושם את כל הדפים (Views) של האפליקציה ב-DI Container כ-Transient.
    /// </summary>
    /// <param name="builder">בונה האפליקציה של .NET MAUI.</param>
    /// <returns>אותו <see cref="MauiAppBuilder"/> לשרשור קריאות (Fluent API).</returns>
    public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<ProfilePage>();
        return builder;
    }
}
