namespace YojanaSetu.Mobile.Services.Localization;

public interface ILocalizationService
{
    event EventHandler? LanguageChanged;

    string CurrentLanguage { get; }
    string GetString(string key);
    void ApplySavedLanguage();
    Task SetLanguageAsync(string languageCode);
}
