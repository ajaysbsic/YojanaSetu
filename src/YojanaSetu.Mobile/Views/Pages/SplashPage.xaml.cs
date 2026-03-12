using YojanaSetu.Mobile.Services.Localization;

namespace YojanaSetu.Mobile.Views.Pages;

public partial class SplashPage : ContentPage
{
    private bool _started;

    public event EventHandler? StartupCompleted;

    public SplashPage(ILocalizationService localizationService)
    {
        InitializeComponent();
        TitleLabel.Text = localizationService.GetString("AppTitle");
        TaglineLabel.Text = localizationService.GetString("SplashTagline");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_started)
        {
            return;
        }

        _started = true;
        await LogoImage.ScaleToAsync(1, 450, Easing.CubicOut);
        await Task.Delay(900);
        StartupCompleted?.Invoke(this, EventArgs.Empty);
    }
}
