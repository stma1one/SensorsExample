using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using SensorsExample.Models;
using Microsoft.Maui.Storage;

namespace SensorsExample.ViewModels
{
    public  class ProfilePageViewModel : BaseViewModel
    {
        private Profile _profile;
        private int _id;
        private string _name;
        private string _email;
        private string _bio;
        private string _password;

        private string _profileImageUrl;
        public int Id { get => _id; set { if (_id != value) { _id = value; OnPropertyChanged(); } } }
        public string Name { get => _name; set { if (_name != value) { _name = value; OnPropertyChanged(); } } }       
        public string Email { get => _email; set { if (_email != value) { _email = value; OnPropertyChanged(); } } }
        public string Bio { get => _bio; set { if (_bio != value) { _bio = value; OnPropertyChanged(); } } }
        public string ProfileImageUrl { get => _profileImageUrl; set { if (_profileImageUrl != value) { _profileImageUrl = value; OnPropertyChanged(); } } }
        public string Password { get => _password; set { if (_password != value) { _password = value; OnPropertyChanged(); } } }
        public ICommand SaveProfileCommand { get; private set; }
        public ICommand ChangeProfileImageCommand { get; private set; }

        public ProfilePageViewModel()
        {
            _profile = new Profile();
            ProfileImageUrl= "dotnet_bot.png";
            SaveProfileCommand = new Command (async ()=>await SaveProfileAsync());
            ChangeProfileImageCommand = new Command (async ()=>await ChangeProfileImageAsync());

        }

        private async Task ChangeProfileImageAsync()
        {
            string choice = await AppShell.Current.DisplayActionSheetAsync("עדכון תמונת משתמש", "ביטול", null, "צילום חדש", "בחירה מגלריה");
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    if (choice == "צילום חדש")
                    {
                        if (MediaPicker.Default.IsCaptureSupported)
                        {
                            try
                            {
                                FileResult? photo = await MediaPicker.Default.CapturePhotoAsync();

                                if (photo != null)
                                {
                                    // save the file into local storage
                                    string localFilePath = Path.Combine(FileSystem.Current.CacheDirectory, photo.FileName);

                                    using Stream sourceStream = await photo.OpenReadAsync();
                                    using FileStream localFileStream = File.OpenWrite(localFilePath);

                                    await sourceStream.CopyToAsync(localFileStream);
                                    ProfileImageUrl = localFilePath;
                                }
                            }
                            catch (Exception ex)
                            {
                                // Handle any exceptions that may occur during photo capture
                                await AppShell.Current.DisplayAlertAsync("Error", $"An error occurred while capturing the photo: {ex.Message}", "OK");

                            }

                        }
                    }


                    else
                    {


                        try
                        {
                            var files = await MediaPicker.Default.PickPhotosAsync();
                            if (files != null)
                            {
                                string localFilePath = Path.Combine(FileSystem.CacheDirectory, files[0].FileName);

                                using Stream sourceStream = await files[0].OpenReadAsync();
                                using FileStream localFileStream = File.OpenWrite(localFilePath);

                                await sourceStream.CopyToAsync(localFileStream);
                                ProfileImageUrl = localFilePath;
                            }
                        }
                        catch (Exception ex)
                        {
                            // Handle any exceptions that may occur during photo selection
                            await AppShell.Current.DisplayAlertAsync("Error", $"An error occurred while selecting the photo: {ex.Message}", "OK");

                        }
                    }
                });

    }

        

            
        

        private async Task SaveProfileAsync()
        {
           _profile.Id = Id;
           _profile.Name = Name;
           _profile.Email = Email;
           _profile.Bio = Bio;
           _profile.ProfileImageUrl = ProfileImageUrl;
           _profile.Password = Password;
            //שליחת הנתונים לשרת או לדאטהבייס המקומי
            await Task.Delay(1000); // לדמות עיבוד נתונים


            //שמירת הנתונים ב-Preferences וב-SecureStorage
            //https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/storage/preferences?view=net-maui-10.0&tabs=windows
            //מידע רכיבי רגיש כמו סיסמאות לא מומלץ לשמור ב-Preferences אלא ב-SecureStorage
            Preferences.Set("ProfileId", _profile.Id);
            await SecureStorage.SetAsync("Password", _profile.Password);

        }
    }
}


  
