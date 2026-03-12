using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Models.Ui;
using YojanaSetu.Mobile.Services.Localization;

namespace YojanaSetu.Mobile.ViewModels;

public partial class FavoritesViewModel : LocalizedViewModelBase
{
    private readonly ISchemeCacheRepository _cacheRepository;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private int favoriteCount;

    public FavoritesViewModel(ILocalizationService localizationService, ISchemeCacheRepository cacheRepository)
        : base(localizationService)
    {
        _cacheRepository = cacheRepository;
    }

    public string Title => L("FavoritesTitle");
    public string TitleWithCount => $"{Title} ({FavoriteCount})";
    public string EmptyText => L("NoFavorites");
    public string ViewDetailsText => L("ViewDetails");
    public string LoadingText => L("LoadingResults");

    public ObservableCollection<SchemeListItem> Favorites { get; } = [];

    [RelayCommand]
    public async Task LoadAsync()
    {
        try
        {
            IsLoading = true;

            var data = await _cacheRepository.GetBookmarkedSchemesAsync();
            FavoriteCount = data.Count;

            Favorites.Clear();
            foreach (var scheme in data)
            {
                var name = LocalizationService.CurrentLanguage == "hi" && !string.IsNullOrWhiteSpace(scheme.NameHindi)
                    ? scheme.NameHindi!
                    : scheme.NameEnglish;
                name = string.IsNullOrWhiteSpace(name) ? "Not specified" : name;

                var description = LocalizationService.CurrentLanguage == "hi" && !string.IsNullOrWhiteSpace(scheme.DescriptionHindi)
                    ? scheme.DescriptionHindi!
                    : scheme.DescriptionEnglish;
                description = string.IsNullOrWhiteSpace(description) ? "Not specified" : description;

                var benefits = LocalizationService.CurrentLanguage == "hi" && !string.IsNullOrWhiteSpace(scheme.BenefitsHindi)
                    ? scheme.BenefitsHindi!
                    : scheme.BenefitsEnglish;

                Favorites.Add(new SchemeListItem
                {
                    Id = scheme.Id,
                    Name = name,
                    Description = description,
                    LastUpdatedText = BuildLastUpdatedText(scheme.LastSyncedAt == default ? scheme.CreatedAt : scheme.LastSyncedAt),
                    Benefits = benefits,
                    ApplyUrl = scheme.ApplyUrl,
                    IsBookmarked = true
                });
            }

            OnPropertyChanged(nameof(HasFavorites));
        }
        finally
        {
            IsLoading = false;
        }
    }

    public bool HasFavorites => Favorites.Count > 0;

    partial void OnFavoriteCountChanged(int value)
    {
        OnPropertyChanged(nameof(TitleWithCount));
    }

    [RelayCommand]
    private async Task ViewDetailsAsync(SchemeListItem? item)
    {
        if (item is null)
        {
            return;
        }

        if (item.Id == Guid.Empty)
        {
            if (Uri.TryCreate(item.ApplyUrl, UriKind.Absolute, out var applyUri))
            {
                await Launcher.OpenAsync(applyUri);
            }

            return;
        }

        await Shell.Current.GoToAsync($"scheme-detail?schemeId={item.Id}");
    }

    [RelayCommand]
    private async Task ToggleBookmarkAsync(SchemeListItem? item)
    {
        if (item is null)
        {
            return;
        }

        await _cacheRepository.ToggleBookmarkAsync(item.Id);
        Favorites.Remove(item);
        FavoriteCount = Math.Max(0, FavoriteCount - 1);
        OnPropertyChanged(nameof(HasFavorites));
    }

    [RelayCommand]
    private async Task ShareWhatsAppAsync(SchemeListItem? item)
    {
        if (item is null)
        {
            return;
        }

        var text = Uri.EscapeDataString($"{item.Name}\n{item.Description}\n{item.ApplyUrl}");
        await Launcher.OpenAsync($"https://wa.me/?text={text}");
    }

    protected override void OnLanguageChanged()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(TitleWithCount));
        OnPropertyChanged(nameof(EmptyText));
        OnPropertyChanged(nameof(ViewDetailsText));
        OnPropertyChanged(nameof(LoadingText));
        _ = LoadAsync();
    }

    private string BuildLastUpdatedText(DateTime updatedAt)
    {
        var utcUpdatedAt = updatedAt.Kind == DateTimeKind.Utc ? updatedAt : updatedAt.ToUniversalTime();
        var days = Math.Max(0, (DateTime.UtcNow.Date - utcUpdatedAt.Date).Days);
        return $"{L("LastUpdated")}: {days} {L("DaysAgo")}";
    }
}
