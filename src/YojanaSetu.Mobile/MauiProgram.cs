using Microsoft.Extensions.Logging;
using YojanaSetu.Mobile.Configuration;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Services.Api;
using YojanaSetu.Mobile.Services.Localization;
using YojanaSetu.Mobile.Services.Notifications;
using YojanaSetu.Mobile.Services.State;
using YojanaSetu.Mobile.ViewModels;
using YojanaSetu.Mobile.Views.Pages;

namespace YojanaSetu.Mobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("OpenSans-Regular.ttf", "NotoSansDevanagari");
			});

		builder.Services.AddSingleton<ILocalizationService, LocalizationService>();
		builder.Services.AddSingleton<IApiBaseUrlResolver, ApiBaseUrlResolver>();
		builder.Services.AddSingleton<ISchemeCacheRepository, SchemeCacheRepository>();
		builder.Services.AddSingleton<IResultsStateStore, ResultsStateStore>();
		builder.Services.AddSingleton<INotificationService, NotificationService>();
		builder.Services.AddHttpClient<ISchemeService, SchemeService>();

		builder.Services.AddTransient<LanguageViewModel>();
		builder.Services.AddTransient<HomeViewModel>();
		builder.Services.AddTransient<EligibilityViewModel>();
		builder.Services.AddTransient<ResultsViewModel>();
		builder.Services.AddTransient<FavoritesViewModel>();
		builder.Services.AddTransient<SchemeDetailViewModel>();

		builder.Services.AddTransient<LanguagePage>();
		builder.Services.AddTransient<SplashPage>();
		builder.Services.AddTransient<HomePage>();
		builder.Services.AddTransient<EligibilityPage>();
		builder.Services.AddTransient<ResultsPage>();
		builder.Services.AddTransient<FavoritesPage>();
		builder.Services.AddTransient<SchemeDetailPage>();
		builder.Services.AddSingleton<AppShell>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
