using YojanaSetu.Mobile.Services.Localization;
using YojanaSetu.Mobile.Services.Notifications;
using YojanaSetu.Mobile.Views.Pages;

namespace YojanaSetu.Mobile;

public partial class App : Application
{
	private readonly IServiceProvider _serviceProvider;
	private readonly INotificationService _notificationService;

	public App(IServiceProvider serviceProvider, ILocalizationService localizationService, INotificationService notificationService)
	{
		InitializeComponent();
		UserAppTheme = AppTheme.Dark;
		_serviceProvider = serviceProvider;
		_notificationService = notificationService;
		localizationService.ApplySavedLanguage();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var splashPage = _serviceProvider.GetRequiredService<SplashPage>();
		var window = new Window(splashPage);

		_ = InitializeNotificationsAsync();

		splashPage.StartupCompleted += (_, _) =>
		{
			window.Page = _serviceProvider.GetRequiredService<AppShell>();
		};

		return window;
	}

	private async Task InitializeNotificationsAsync()
	{
		try
		{
			await _notificationService.InitializeAsync();
			await _notificationService.SyncDeviceTokenAsync();
		}
		catch
		{
			
		}
	}
}