using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Services.Localization;

namespace YojanaSetu.Mobile.ViewModels;

public partial class LanguageViewModel : LocalizedViewModelBase
{
    private readonly ISchemeCacheRepository _cacheRepository;

    [ObservableProperty]
    private string selectedLanguage = "en";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private int favoriteCount;

    public LanguageViewModel(ILocalizationService localizationService, ISchemeCacheRepository cacheRepository)
        : base(localizationService)
    {
        _cacheRepository = cacheRepository;
        selectedLanguage = localizationService.CurrentLanguage;
    }

    public string Title => L("SelectLanguage");
    public string ContinueText => L("Continue");
    public string FavoritesText => L("FavoritesTitle");
    public string FavoritesButtonText => $"{FavoritesText} ({FavoriteCount})";

    [RelayCommand]
    private Task SelectEnglishAsync() => SetLanguageAsync("en");

    [RelayCommand]
    private Task SelectHindiAsync() => SetLanguageAsync("hi");

    [RelayCommand]
    private async Task ContinueAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            await LocalizationService.SetLanguageAsync(SelectedLanguage);
            await Shell.Current.GoToAsync("home");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private Task OpenFavoritesAsync() => Shell.Current.GoToAsync("favorites");

    [RelayCommand]
    private async Task LoadFavoritesCountAsync()
    {
        var bookmarkedIds = await _cacheRepository.GetBookmarkedIdsAsync();
        FavoriteCount = bookmarkedIds.Count;
    }

    partial void OnFavoriteCountChanged(int value)
    {
        OnPropertyChanged(nameof(FavoritesButtonText));
    }

    protected override void OnLanguageChanged()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(ContinueText));
        OnPropertyChanged(nameof(FavoritesText));
        OnPropertyChanged(nameof(FavoritesButtonText));
    }

    private async Task SetLanguageAsync(string languageCode)
    {
        await LocalizationService.SetLanguageAsync(languageCode);
        SelectedLanguage = languageCode;
    }
}
