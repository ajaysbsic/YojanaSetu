using CommunityToolkit.Mvvm.ComponentModel;
using YojanaSetu.Mobile.Services.Localization;

namespace YojanaSetu.Mobile.ViewModels;

public abstract partial class LocalizedViewModelBase : ObservableObject
{
    protected readonly ILocalizationService LocalizationService;

    protected LocalizedViewModelBase(ILocalizationService localizationService)
    {
        LocalizationService = localizationService;
        LocalizationService.LanguageChanged += (_, _) => OnLanguageChanged();
    }

    protected string L(string key) => LocalizationService.GetString(key);

    protected virtual void OnLanguageChanged()
    {
    }
}
