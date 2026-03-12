using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Models.Api;
using YojanaSetu.Mobile.Models.Ui;
using YojanaSetu.Mobile.Services.Localization;
using YojanaSetu.Mobile.Services.State;

namespace YojanaSetu.Mobile.ViewModels;

public partial class ResultsViewModel : LocalizedViewModelBase
{
    private readonly IResultsStateStore _resultsStateStore;
    private readonly ISchemeCacheRepository _cacheRepository;

    [ObservableProperty]
    private bool isCachedMode;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private int favoriteCount;

    public ResultsViewModel(
        ILocalizationService localizationService,
        IResultsStateStore resultsStateStore,
        ISchemeCacheRepository cacheRepository)
        : base(localizationService)
    {
        _resultsStateStore = resultsStateStore;
        _cacheRepository = cacheRepository;
    }

    public string Title => L("ResultsTitle");
    public string ViewDetailsText => L("ViewDetails");
    public string NoResultsText => L("NoResults");
    public string LoadingText => L("LoadingResults");
    public string MatchScoreLabel => L("MatchScore");
    public string FavoritesText => L("FavoritesTitle");
    public string FavoritesButtonText => $"{FavoritesText} ({FavoriteCount})";

    public ObservableCollection<SchemeListItem> Schemes { get; } = [];

    public void RefreshLocalizedText()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(ViewDetailsText));
        OnPropertyChanged(nameof(NoResultsText));
        OnPropertyChanged(nameof(LoadingText));
        OnPropertyChanged(nameof(FavoritesText));
        OnPropertyChanged(nameof(FavoritesButtonText));
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        try
        {
            IsLoading = true;

            var data = _resultsStateStore.CurrentResults;
            IsCachedMode = false;
            var matchScores = _resultsStateStore.MatchScores;

            if (data.Count == 0)
            {
                var cached = await _cacheRepository.GetLastEligibilityResultsAsync();
                data = cached.Schemes;
                matchScores = cached.MatchScores;
                _resultsStateStore.MatchScores = cached.MatchScores;
                IsCachedMode = data.Count > 0;
            }

            var bookmarkIds = await _cacheRepository.GetBookmarkedIdsAsync();
            FavoriteCount = bookmarkIds.Count;

            Schemes.Clear();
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

                Schemes.Add(new SchemeListItem
                {
                    Id = scheme.Id,
                    Name = name,
                    Description = description,
                    LastUpdatedText = BuildLastUpdatedText(scheme.LastSyncedAt == default ? scheme.CreatedAt : scheme.LastSyncedAt),
                    Benefits = benefits,
                    ApplyUrl = scheme.ApplyUrl,
                    IsBookmarked = bookmarkIds.Contains(scheme.Id),
                    HasMatchScore = matchScores.TryGetValue(scheme.Id, out _),
                    MatchScoreText = matchScores.TryGetValue(scheme.Id, out var score) ? $"{MatchScoreLabel}: {score}%" : string.Empty
                });
            }

            StatusMessage = IsCachedMode
                ? L("CachedMode")
                : _resultsStateStore.StatusMessage;

            OnPropertyChanged(nameof(HasResults));
        }
        finally
        {
            IsLoading = false;
        }
    }

    public bool HasResults => Schemes.Count > 0;

    partial void OnFavoriteCountChanged(int value)
    {
        OnPropertyChanged(nameof(FavoritesButtonText));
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
        item.IsBookmarked = !item.IsBookmarked;
        FavoriteCount += item.IsBookmarked ? 1 : -1;
        OnPropertyChanged(nameof(Schemes));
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

    [RelayCommand]
    private Task OpenFavoritesAsync() => Shell.Current.GoToAsync("favorites");

    protected override void OnLanguageChanged()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(ViewDetailsText));
        OnPropertyChanged(nameof(NoResultsText));
        OnPropertyChanged(nameof(LoadingText));
        OnPropertyChanged(nameof(MatchScoreLabel));
        OnPropertyChanged(nameof(FavoritesText));
        OnPropertyChanged(nameof(FavoritesButtonText));
        _ = LoadAsync();
    }

    private string BuildLastUpdatedText(DateTime updatedAt)
    {
        var utcUpdatedAt = updatedAt.Kind == DateTimeKind.Utc ? updatedAt : updatedAt.ToUniversalTime();
        var days = Math.Max(0, (DateTime.UtcNow.Date - utcUpdatedAt.Date).Days);
        return $"{L("LastUpdated")}: {days} {L("DaysAgo")}";
    }
}
