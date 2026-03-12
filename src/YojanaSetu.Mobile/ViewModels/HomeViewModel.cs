using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Models.Api;
using YojanaSetu.Mobile.Services.Api;
using YojanaSetu.Mobile.Services.Localization;
using YojanaSetu.Mobile.Services.State;

namespace YojanaSetu.Mobile.ViewModels;

public partial class HomeViewModel : LocalizedViewModelBase
{
    private readonly ISchemeService _schemeService;
    private readonly ISchemeCacheRepository _cacheRepository;
    private readonly IResultsStateStore _resultsStateStore;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private int favoriteCount;

    [ObservableProperty]
    private int categoryCount;

    [ObservableProperty]
    private int trendingCount;

    [ObservableProperty]
    private string cacheStatusText = string.Empty;

    public ObservableCollection<string> TrendingPreview { get; } = [];

    public HomeViewModel(
        ILocalizationService localizationService,
        ISchemeService schemeService,
        ISchemeCacheRepository cacheRepository,
        IResultsStateStore resultsStateStore)
        : base(localizationService)
    {
        _schemeService = schemeService;
        _cacheRepository = cacheRepository;
        _resultsStateStore = resultsStateStore;
    }

    public string Title => L("HomeTitle");
    public string Subtitle => L("HomeSubtitle");
    public string CheckEligibilityText => L("CheckEligibility");
    public string SchemesForFarmersText => L("SchemesForFarmers");
    public string SchemesForStudentsText => L("SchemesForStudents");
    public string SchemesForWomenText => L("SchemesForWomen");
    public string TrendingSchemesText => L("TrendingSchemes");
    public string FavoritesText => L("FavoritesTitle");
    public string FavoritesButtonText => $"{FavoritesText} ({FavoriteCount})";
    public string LoadingText => L("LoadingResults");

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            var bookmarkedIds = await _cacheRepository.GetBookmarkedIdsAsync();
            FavoriteCount = bookmarkedIds.Count;

            var usingCache = false;

            IReadOnlyList<string> categories;
            IReadOnlyList<TrendingSchemeDto> trending;
            try
            {
                categories = await _schemeService.GetCategoriesAsync();
                trending = await _schemeService.GetTrendingSchemesAsync(days: 7, take: 5);
                var topSchemes = await _schemeService.GetSchemesAsync();

                await _cacheRepository.SaveCategoriesAsync(categories);
                await _cacheRepository.SaveTrendingSchemesAsync(trending);
                await _cacheRepository.SaveTopSchemesAsync(topSchemes.Take(20));
            }
            catch
            {
                usingCache = true;
                categories = await _cacheRepository.GetCachedCategoriesAsync();
                trending = await _cacheRepository.GetCachedTrendingSchemesAsync();
            }

            CategoryCount = categories.Count;
            TrendingCount = trending.Count;

            TrendingPreview.Clear();
            foreach (var item in trending.Take(3))
            {
                TrendingPreview.Add($"{item.SchemeName} ({item.Views})");
            }

            CacheStatusText = usingCache
                ? L("HomeUsingCache")
                : string.Empty;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private Task OpenEligibilityAsync() => Shell.Current.GoToAsync("eligibility");

    [RelayCommand]
    private Task OpenFavoritesAsync() => Shell.Current.GoToAsync("favorites");

    [RelayCommand]
    private Task OpenFarmersAsync() => OpenCategoryInternalAsync("Farmer", L("SchemesForFarmers"));

    [RelayCommand]
    private Task OpenStudentsAsync() => OpenCategoryInternalAsync("Student", L("SchemesForStudents"));

    [RelayCommand]
    private Task OpenWomenAsync() => OpenCategoryInternalAsync("Women", L("SchemesForWomen"));

    [RelayCommand]
    private async Task OpenTrendingAsync()
    {
        IReadOnlyList<TrendingSchemeDto> trending;
        try
        {
            trending = await _schemeService.GetTrendingSchemesAsync(days: 7, take: 10);
            await _cacheRepository.SaveTrendingSchemesAsync(trending);
        }
        catch
        {
            trending = await _cacheRepository.GetCachedTrendingSchemesAsync();
        }

        if (trending.Count == 0)
        {
            return;
        }

        IReadOnlyList<SchemeDto> catalog;
        try
        {
            catalog = await _schemeService.GetSchemesAsync();
            await _cacheRepository.SaveTopSchemesAsync(catalog.Take(30));
        }
        catch
        {
            catalog = await _cacheRepository.GetCachedTopSchemesAsync();
        }

        var byId = catalog.ToDictionary(s => s.Id, s => s);
        var schemes = trending
            .Select(item => byId.TryGetValue(item.SchemeId, out var scheme)
                ? scheme
                : new SchemeDto
                {
                    Id = item.SchemeId,
                    NameEnglish = item.SchemeName,
                    DescriptionEnglish = item.Category,
                    BenefitsEnglish = item.State,
                    ApplyUrl = item.ApplyUrl,
                    CreatedAt = DateTime.UtcNow,
                    LastSyncedAt = DateTime.UtcNow
                })
            .ToList();

        _resultsStateStore.CurrentResults = schemes;
        _resultsStateStore.MatchScores = new Dictionary<Guid, int>();
        _resultsStateStore.StatusMessage = L("TrendingSchemes");
        await Shell.Current.GoToAsync("results");
    }

    partial void OnFavoriteCountChanged(int value)
    {
        OnPropertyChanged(nameof(FavoritesButtonText));
    }

    protected override void OnLanguageChanged()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Subtitle));
        OnPropertyChanged(nameof(CheckEligibilityText));
        OnPropertyChanged(nameof(SchemesForFarmersText));
        OnPropertyChanged(nameof(SchemesForStudentsText));
        OnPropertyChanged(nameof(SchemesForWomenText));
        OnPropertyChanged(nameof(TrendingSchemesText));
        OnPropertyChanged(nameof(FavoritesText));
        OnPropertyChanged(nameof(FavoritesButtonText));
        OnPropertyChanged(nameof(LoadingText));
        _ = LoadAsync();
    }

    private async Task OpenCategoryInternalAsync(string category, string statusMessage)
    {
        IReadOnlyList<SchemeDto> schemes;
        try
        {
            schemes = await _schemeService.GetSchemesByCategoryAsync(category, take: 30);
            await _cacheRepository.SaveTopSchemesAsync(schemes);
        }
        catch
        {
            schemes = await _cacheRepository.GetCachedTopSchemesAsync();
        }

        _resultsStateStore.CurrentResults = schemes;
        _resultsStateStore.MatchScores = new Dictionary<Guid, int>();
        _resultsStateStore.StatusMessage = statusMessage;

        await Shell.Current.GoToAsync("results");
    }
}