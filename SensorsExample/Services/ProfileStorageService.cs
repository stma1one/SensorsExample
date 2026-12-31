using Microsoft.Maui.Storage;

namespace SensorsExample.Services;

/// <summary>
/// מימוש שירות שמירת הפרופיל באמצעות <see cref="Preferences"/> למידע לא-רגיש
/// ו-<see cref="SecureStorage"/> למידע רגיש (סיסמה).
/// </summary>
public class ProfileStorageService : IProfileStorageService
{
    private const string ProfileIdKey = "ProfileId";
    private const string PasswordKey = "Password";

    /// <inheritdoc />
    public void SaveProfileId(int profileId)
    {
        Preferences.Default.Set(ProfileIdKey, profileId);
    }

    /// <inheritdoc />
    public int GetProfileId()
    {
        return Preferences.Default.Get(ProfileIdKey, 0);
    }

    /// <inheritdoc />
    public async Task SavePasswordAsync(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            SecureStorage.Default.Remove(PasswordKey);
            return;
        }

        await SecureStorage.Default.SetAsync(PasswordKey, password);
    }

    /// <inheritdoc />
    public async Task<string?> GetPasswordAsync()
    {
        return await SecureStorage.Default.GetAsync(PasswordKey);
    }
}

