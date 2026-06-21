using MauiApp.Services;

namespace MauiApp.Views;

public partial class LogoutPage : ContentPage
{
    public LogoutPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var auth = ServiceProviderHolder.ServiceProvider?.GetService<IAuthService>();
        if (auth != null)
        {
            await auth.LogoutAsync();
        }
        await Shell.Current.GoToAsync("//products");
        await Shell.Current.GoToAsync("login");
    }
}
