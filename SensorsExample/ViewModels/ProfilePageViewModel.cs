using System.Windows.Input;
using SensorsExample.Models;
using SensorsExample.Services;

namespace SensorsExample.ViewModels;

/// <summary>
/// ViewModel עבור מסך הפרופיל (<c>ProfilePage</c>).
/// מנהל את נתוני הפרופיל, החלפת תמונת הפרופיל (מצלמה / גלריה),
/// שמירה ב-<c>Preferences</c> (מזהה לא-רגיש) וב-<c>SecureStorage</c> (סיסמה מוצפנת),
/// ומצב טעינה (<see cref="IsLoading"/>) עם בקרת <c>CanExecute</c> בפקודות.
/// </summary>
public class ProfilePageViewModel : BaseViewModel
{
    private readonly IProfileStorageService _profileStorageService;
    private readonly IMediaPickerService _mediaPickerService;
    private readonly Profile _profile;

    private int _id;
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _bio = string.Empty;
    private string _password = string.Empty;
    private string _profileImageUrl = "dotnet_bot.png";
    private bool _isLoading;
    private string _statusMessage = string.Empty;

    /// <summary>
    /// מזהה המשתמש (נשמר ב-Preferences).
    /// </summary>
    public int Id
    {
        get => _id;
        set
        {
            if (_id == value) return;
            _id = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// שם המשתמש.
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// כתובת הדואר האלקטרוני של המשתמש.
    /// </summary>
    public string Email
    {
        get => _email;
        set
        {
            if (_email == value) return;
            _email = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// תיאור קצר על המשתמש.
    /// </summary>
    public string Bio
    {
        get => _bio;
        set
        {
            if (_bio == value) return;
            _bio = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// סיסמת המשתמש (נשמרת ב-SecureStorage בלבד).
    /// </summary>
    public string Password
    {
        get => _password;
        set
        {
            if (_password == value) return;
            _password = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// נתיב מקומי או שם קובץ לתמונת הפרופיל המוצגת במסך.
    /// </summary>
    public string ProfileImageUrl
    {
        get => _profileImageUrl;
        set
        {
            if (_profileImageUrl == value) return;
            _profileImageUrl = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// מציין האם מתבצעת כעת פעולה אסינכרונית (שמירה או בחירת תמונה).
    /// מעדכן אוטומטית את מצב הזמינות (<c>CanExecute</c>) של הפקודות.
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value) return;
            _isLoading = value;
            OnPropertyChanged();
            (SaveProfileCommand as Command)?.ChangeCanExecute();
            (ChangeProfileImageCommand as Command)?.ChangeCanExecute();
            (LoadCredentialsCommand as Command)?.ChangeCanExecute();
        }
    }

    /// <summary>
    /// הודעת מצב או משוב למשתמש לאחר שמירה או החלפת תמונה.
    /// </summary>
    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (_statusMessage == value) return;
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// פקודה לשמירת נתוני הפרופיל באחסון המקומי (Preferences + SecureStorage).
    /// </summary>
    public ICommand SaveProfileCommand { get; }

    /// <summary>
    /// פקודה לפתיחת תפריט בחירת תמונה (צילום במצלמה או בחירה מגלריה).
    /// </summary>
    public ICommand ChangeProfileImageCommand { get; }

    /// <summary>
    /// פקודה לטעינת מזהה הפרופיל (<c>Preferences</c>) והסיסמה (<c>SecureStorage</c>) השמורים בלחיצת כפתור.
    /// </summary>
    public ICommand LoadCredentialsCommand { get; }

    /// <summary>
    /// בונה מופע חדש של <see cref="ProfilePageViewModel"/> באמצעות הזרקת תלויות (DI).
    /// </summary>
    /// <param name="profileStorageService">שירות לשמירה וקריאה מ-Preferences ומ-SecureStorage.</param>
    /// <param name="mediaPickerService">שירות לצילום ובחירת תמונות מהמכשיר.</param>
    public ProfilePageViewModel(
        IProfileStorageService profileStorageService,
        IMediaPickerService mediaPickerService)
    {
        _profileStorageService = profileStorageService ?? throw new ArgumentNullException(nameof(profileStorageService));
        _mediaPickerService = mediaPickerService ?? throw new ArgumentNullException(nameof(mediaPickerService));
        _profile = new Profile();

        SaveProfileCommand = new Command(
            execute: async () => await SaveProfileAsync(),
            canExecute: () => !IsLoading);

        ChangeProfileImageCommand = new Command(
            execute: async () => await ChangeProfileImageAsync(),
            canExecute: () => !IsLoading);

        LoadCredentialsCommand = new Command(
            execute: async () => await LoadSavedCredentialsAsync(),
            canExecute: () => !IsLoading);
    }

    /// <summary>
    /// טוען את מזהה הפרופיל והסיסמה השמורים מתוך השירותים המוזרקים ומעדכן את ממשק המשתמש על ה-<c>MainThread</c>.
    /// </summary>
    /// <returns>משימה אסינכרונית המסתיימת עם טעינת הנתונים.</returns>
    public async Task LoadSavedCredentialsAsync()
    {
        await RunOnMainThreadAsync(() => IsLoading = true);
        try
        {
            int savedId = _profileStorageService.GetProfileId();
            string savedPassword = await _profileStorageService.GetPasswordAsync() ?? string.Empty;

            await RunOnMainThreadAsync(() =>
            {
                Id = savedId;
                Password = savedPassword;
                StatusMessage = "הנתונים השמורים נטענו בהצלחה (Preferences + SecureStorage).";
            });
        }
        catch (Exception ex)
        {
            await RunOnMainThreadAsync(() =>
                StatusMessage = $"שגיאה בטעינת נתונים שמורים: {ex.Message}");
        }
        finally
        {
            await RunOnMainThreadAsync(() => IsLoading = false);
        }
    }

    /// <summary>
    /// מעדכן את תמונת הפרופיל בהתאם לבחירת המשתמש: מצלמה (<c>"צילום חדש"</c>) או גלריה (<c>"בחירה מגלריה"</c>).
    /// בודק במפורש את הבחירה כדי למנוע פתיחת הגלריה בעת לחיצה על "ביטול",
    /// ומעדכן תכונות מקושרות ל-UI על ה-`MainThread`.
    /// </summary>
    /// <param name="choice">האפשרות שנבחרה מתפריט הפעולות.</param>
    /// <returns>משימה אסינכרונית המסתיימת לאחר עדכון הנתיב או ביטול הפעולה.</returns>
    public async Task ApplyProfileImageChoiceAsync(string? choice)
    {
        if (choice == "צילום חדש")
        {
            if (!_mediaPickerService.IsCaptureSupported)
            {
                await RunOnMainThreadAsync(() => StatusMessage = "המכשיר אינו תומך בצילום במצלמה.");
                return;
            }

            string? capturedPath = await _mediaPickerService.CapturePhotoAsync();
            if (!string.IsNullOrEmpty(capturedPath))
            {
                await RunOnMainThreadAsync(() =>
                {
                    ProfileImageUrl = capturedPath;
                    StatusMessage = "התמונה צולמה ונשמרה במטמון הפרטי של האפליקציה.";
                });
            }
        }
        else if (choice == "בחירה מגלריה")
        {
            string? pickedPath = await _mediaPickerService.PickPhotoAsync();
            if (!string.IsNullOrEmpty(pickedPath))
            {
                await RunOnMainThreadAsync(() =>
                {
                    ProfileImageUrl = pickedPath;
                    StatusMessage = "התמונה נבחרה מהגלריה בהצלחה.";
                });
            }
        }
    }

    /// <summary>
    /// מריץ פעולת עדכון ממשק משתמש על ה-`MainThread` כשיש צורך (באפליקציה אמיתית),
    /// ומריץ ישירות בסביבת בדיקות יחידה (ללא UI Dispatcher).
    /// </summary>
    private static Task RunOnMainThreadAsync(Action action)
    {
        try
        {
            if (MainThread.IsMainThread)
            {
                action();
                return Task.CompletedTask;
            }

            return MainThread.InvokeOnMainThreadAsync(action);
        }
        catch (NotImplementedException)
        {
            action();
            return Task.CompletedTask;
        }
        catch (InvalidOperationException)
        {
            action();
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// מציג תפריט בחירה למשתמש ומפעיל את שירות המצלמה או בורר התמונות בהתאם לבחירה.
    /// מבטיח שעדכון ממשק המשתמש (`IsLoading`, `ProfileImageUrl`, `StatusMessage`, התראות) יבוצע על ה-`MainThread`.
    /// </summary>
    private async Task ChangeProfileImageAsync()
    {
        if (AppShell.Current == null)
        {
            return;
        }

        string? choice = await AppShell.Current.DisplayActionSheetAsync(
            "עדכון תמונת משתמש",
            "ביטול",
            null,
            "צילום חדש",
            "בחירה מגלריה");

        if (string.IsNullOrEmpty(choice) || choice == "ביטול")
        {
            return;
        }

        await MainThread.InvokeOnMainThreadAsync(() => IsLoading = true);
        try
        {
            await ApplyProfileImageChoiceAsync(choice);
        }
        catch (Exception ex)
        {
            string errorMessage = $"שגיאה בעדכון התמונה: {ex.Message}";
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                StatusMessage = errorMessage;
                if (AppShell.Current != null)
                {
                    await AppShell.Current.DisplayAlertAsync("שגיאה", StatusMessage, "אישור");
                }
            });
        }
        finally
        {
            await MainThread.InvokeOnMainThreadAsync(() => IsLoading = false);
        }
    }

    /// <summary>
    /// מעתיק את הנתונים מה-ViewModel למודל <see cref="Profile"/> ושומר מידע לא-רגיש ב-Preferences
    /// וסיסמה מוצפנת ב-SecureStorage.
    /// </summary>
    public async Task SaveProfileAsync()
    {
        IsLoading = true;
        try
        {
            _profile.Id = Id;
            _profile.Name = Name;
            _profile.Email = Email;
            _profile.Bio = Bio;
            _profile.ProfileImageUrl = ProfileImageUrl;
            _profile.Password = Password;

            // דימוי שמירה לשרת או למסד נתונים מקומי
            await Task.Delay(500);

            _profileStorageService.SaveProfileId(_profile.Id);
            await _profileStorageService.SavePasswordAsync(_profile.Password);
            StatusMessage = "הפרופיל נשמר בהצלחה (Id ב-Preferences, סיסמה ב-SecureStorage).";
        }
        catch (Exception ex)
        {
            StatusMessage = $"שגיאה בשמירת הפרופיל: {ex.Message}";
            if (AppShell.Current != null)
            {
                await AppShell.Current.DisplayAlertAsync("שגיאה", StatusMessage, "אישור");
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}
