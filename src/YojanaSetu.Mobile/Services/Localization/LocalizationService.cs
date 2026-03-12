using System.Globalization;
using System.Reflection;
using System.Resources;
using YojanaSetu.Mobile.Data.Cache;

namespace YojanaSetu.Mobile.Services.Localization;

public sealed class LocalizationService : ILocalizationService
{
    private static readonly ResourceManager ResourceManager = new(
        "YojanaSetu.Mobile.Resources.Strings.Strings",
        Assembly.GetExecutingAssembly());

    public event EventHandler? LanguageChanged;

    public string CurrentLanguage { get; private set; } = "en";

    public string GetString(string key)
    {
        var text = ResourceManager.GetString(key, CultureInfo.CurrentUICulture);
        return string.IsNullOrWhiteSpace(text) ? key : text;
    }

    public void ApplySavedLanguage()
    {
        var languageCode = Preferences.Get(CacheConstants.LanguagePreferenceKey, "en");
        SetLanguage(languageCode);
    }

    public Task SetLanguageAsync(string languageCode)
    {
        SetLanguage(languageCode);
        Preferences.Set(CacheConstants.LanguagePreferenceKey, languageCode);
        LanguageChanged?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    private void SetLanguage(string languageCode)
    {
        CurrentLanguage = languageCode;
        var cultureName = languageCode.Equals("hi", StringComparison.OrdinalIgnoreCase)
            ? "hi-IN"
            : "en-IN";

        var culture = CultureInfo.GetCultureInfo(cultureName);

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
    }
}
