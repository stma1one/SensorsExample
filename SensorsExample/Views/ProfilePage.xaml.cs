using SensorsExample.ViewModels;

namespace SensorsExample.Views;

public partial class ProfilePage : ContentPage
{
	public ProfilePage()
	{
		InitializeComponent();
        BindingContext = new ProfilePageViewModel();
    }
}