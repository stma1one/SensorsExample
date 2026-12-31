using SensorsExample.Services;
using SensorsExample.ViewModels;
using Xunit;

namespace SensorsExample.Tests;

/// <summary>
/// בדיקות יחידה (Unit Tests) עבור <see cref="ProfilePageViewModel"/> באמצעות <c>xunit.v3</c>.
/// משתמשות בתת-מחלקות דמה (Fakes) היורשות מ-<see cref="ProfileStorageService"/> ומ-<see cref="MediaPickerService"/>
/// כדי לבודד את הלוגיקה מתלות ב-Preferences, SecureStorage ומצלמת המכשיר ללא ממשקים מיותרים.
/// </summary>
public class ProfilePageViewModelTests
{
    private sealed class FakeProfileStorageService : ProfileStorageService
    {
        public int SavedProfileId { get; set; }
        public string? SavedPassword { get; set; }
        public int SaveProfileIdCalls { get; private set; }
        public int SavePasswordCalls { get; private set; }

        public override void SaveProfileId(int profileId)
        {
            SavedProfileId = profileId;
            SaveProfileIdCalls++;
        }

        public override int GetProfileId() => SavedProfileId;

        public override Task SavePasswordAsync(string password)
        {
            SavedPassword = password;
            SavePasswordCalls++;
            return Task.CompletedTask;
        }

        public override Task<string?> GetPasswordAsync() => Task.FromResult(SavedPassword);
    }

    private sealed class FakeMediaPickerService : MediaPickerService
    {
        public bool CaptureSupported { get; set; } = true;
        public override bool IsCaptureSupported => CaptureSupported;
        public string? NextCapturedPath { get; set; }
        public string? NextPickedPath { get; set; }
        public int CaptureCalls { get; private set; }
        public int PickCalls { get; private set; }

        public override Task<string?> CapturePhotoAsync()
        {
            CaptureCalls++;
            return Task.FromResult(NextCapturedPath);
        }

        public override Task<string?> PickPhotoAsync()
        {
            PickCalls++;
            return Task.FromResult(NextPickedPath);
        }
    }

    [Fact]
    public void Constructor_SetsDefaultImageAndEnablesCommands()
    {
        // Arrange & Act
        var vm = new ProfilePageViewModel(new FakeProfileStorageService(), new FakeMediaPickerService());

        // Assert
        Assert.Equal("dotnet_bot.png", vm.ProfileImageUrl);
        Assert.False(vm.IsLoading);
        Assert.True(vm.SaveProfileCommand.CanExecute(null));
        Assert.True(vm.ChangeProfileImageCommand.CanExecute(null));
        Assert.True(vm.LoadCredentialsCommand.CanExecute(null));
    }

    [Fact]
    public async Task SaveProfileAsync_SavesIdAndPasswordToStorageService()
    {
        // Arrange
        var storage = new FakeProfileStorageService();
        var vm = new ProfilePageViewModel(storage, new FakeMediaPickerService())
        {
            Id = 42,
            Name = "דנה לוי",
            Email = "dana@example.com",
            Password = "SecretPassword123!",
            Bio = "תלמידת סייבר"
        };

        // Act
        await vm.SaveProfileAsync();

        // Assert
        Assert.Equal(42, storage.SavedProfileId);
        Assert.Equal(1, storage.SaveProfileIdCalls);
        Assert.Equal("SecretPassword123!", storage.SavedPassword);
        Assert.Equal(1, storage.SavePasswordCalls);
        Assert.False(vm.IsLoading);
        Assert.Contains("Preferences", vm.StatusMessage);
        Assert.Contains("SecureStorage", vm.StatusMessage);
    }

    [Fact]
    public async Task LoadSavedCredentialsAsync_LoadsIdAndPasswordFromStorage()
    {
        // Arrange
        var storage = new FakeProfileStorageService
        {
            SavedProfileId = 101,
            SavedPassword = "SavedValue!"
        };
        var vm = new ProfilePageViewModel(storage, new FakeMediaPickerService());

        // Act
        await vm.LoadSavedCredentialsAsync();

        // Assert
        Assert.Equal(101, vm.Id);
        Assert.Equal("SavedValue!", vm.Password);
        Assert.False(vm.IsLoading);
    }

    [Fact]
    public async Task ApplyProfileImageChoiceAsync_CapturePhoto_UpdatesProfileImageUrl()
    {
        // Arrange
        var media = new FakeMediaPickerService { NextCapturedPath = "/cache/captured.jpg" };
        var vm = new ProfilePageViewModel(new FakeProfileStorageService(), media);

        // Act
        await vm.ApplyProfileImageChoiceAsync("צילום חדש");

        // Assert
        Assert.Equal(1, media.CaptureCalls);
        Assert.Equal(0, media.PickCalls);
        Assert.Equal("/cache/captured.jpg", vm.ProfileImageUrl);
    }

    [Fact]
    public async Task ApplyProfileImageChoiceAsync_PickPhoto_UpdatesProfileImageUrl()
    {
        // Arrange
        var media = new FakeMediaPickerService { NextPickedPath = "/cache/gallery.jpg" };
        var vm = new ProfilePageViewModel(new FakeProfileStorageService(), media);

        // Act
        await vm.ApplyProfileImageChoiceAsync("בחירה מגלריה");

        // Assert
        Assert.Equal(0, media.CaptureCalls);
        Assert.Equal(1, media.PickCalls);
        Assert.Equal("/cache/gallery.jpg", vm.ProfileImageUrl);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ביטול")]
    [InlineData("אפשרות לא קיימת")]
    public async Task ApplyProfileImageChoiceAsync_CancelOrUnknown_DoesNotInvokePicker(string? choice)
    {
        // Arrange
        var media = new FakeMediaPickerService
        {
            NextCapturedPath = "/cache/captured.jpg",
            NextPickedPath = "/cache/gallery.jpg"
        };
        var vm = new ProfilePageViewModel(new FakeProfileStorageService(), media);

        // Act
        await vm.ApplyProfileImageChoiceAsync(choice);

        // Assert
        Assert.Equal(0, media.CaptureCalls);
        Assert.Equal(0, media.PickCalls);
        Assert.Equal("dotnet_bot.png", vm.ProfileImageUrl);
    }

    [Fact]
    public async Task ApplyProfileImageChoiceAsync_CaptureNotSupported_SetsStatusMessage()
    {
        // Arrange
        var media = new FakeMediaPickerService { CaptureSupported = false };
        var vm = new ProfilePageViewModel(new FakeProfileStorageService(), media);

        // Act
        await vm.ApplyProfileImageChoiceAsync("צילום חדש");

        // Assert
        Assert.Equal(0, media.CaptureCalls);
        Assert.Equal("dotnet_bot.png", vm.ProfileImageUrl);
        Assert.NotEmpty(vm.StatusMessage);
    }

    [Fact]
    public void IsLoading_True_DisablesCommandsCanExecute()
    {
        // Arrange
        var vm = new ProfilePageViewModel(new FakeProfileStorageService(), new FakeMediaPickerService());

        // Act
        vm.IsLoading = true;

        // Assert
        Assert.False(vm.SaveProfileCommand.CanExecute(null));
        Assert.False(vm.ChangeProfileImageCommand.CanExecute(null));
        Assert.False(vm.LoadCredentialsCommand.CanExecute(null));

        // Act (reset)
        vm.IsLoading = false;

        // Assert
        Assert.True(vm.SaveProfileCommand.CanExecute(null));
        Assert.True(vm.ChangeProfileImageCommand.CanExecute(null));
        Assert.True(vm.LoadCredentialsCommand.CanExecute(null));
    }
}

