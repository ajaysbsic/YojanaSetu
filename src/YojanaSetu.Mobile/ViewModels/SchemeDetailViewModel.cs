using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Models.Api;
using YojanaSetu.Mobile.Services.Api;
using YojanaSetu.Mobile.Services.Localization;

namespace YojanaSetu.Mobile.ViewModels;

public partial class SchemeDetailViewModel : LocalizedViewModelBase
{
    private readonly ISchemeService _schemeService;
    private readonly ISchemeCacheRepository _cacheRepository;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string benefits = string.Empty;

    [ObservableProperty]
    private string requiredDocuments = "Aadhaar Card, Income Certificate, Domicile Certificate";

    [ObservableProperty]
    private string applyUrl = string.Empty;

    [ObservableProperty]
    private string lastUpdatedText = string.Empty;

    public SchemeDetailViewModel(
        ILocalizationService localizationService,
        ISchemeService schemeService,
        ISchemeCacheRepository cacheRepository)
        : base(localizationService)
    {
        _schemeService = schemeService;
        _cacheRepository = cacheRepository;
    }

    public string DetailsTitle => L("SchemeDetails");
    public string BenefitsLabel => L("Benefits");
    public string RequiredDocumentsLabel => L("RequiredDocuments");
    public string LastUpdatedLabel => L("LastUpdated");
    public string ApplyNowText => L("ApplyNow");

    public async Task LoadAsync(Guid id)
    {
        var scheme = await _schemeService.GetSchemeDetailsAsync(id);
        if (scheme is null)
        {
            scheme = await _cacheRepository.GetCachedSchemeByIdAsync(id);
            if (scheme is null)
            {
                return;
            }
        }

        ApplyScheme(scheme);
    }

    [RelayCommand]
    private async Task OpenApplyUrlAsync()
    {
        if (!string.IsNullOrWhiteSpace(ApplyUrl))
        {
            await Browser.OpenAsync(ApplyUrl, BrowserLaunchMode.SystemPreferred);
        }
    }

    protected override void OnLanguageChanged()
    {
        OnPropertyChanged(nameof(DetailsTitle));
        OnPropertyChanged(nameof(BenefitsLabel));
        OnPropertyChanged(nameof(RequiredDocumentsLabel));
        OnPropertyChanged(nameof(LastUpdatedLabel));
        OnPropertyChanged(nameof(ApplyNowText));
    }

    private void ApplyScheme(SchemeDto scheme)
    {
        var useHindi = LocalizationService.CurrentLanguage == "hi";

        Title = useHindi && !string.IsNullOrWhiteSpace(scheme.NameHindi) ? scheme.NameHindi! : scheme.NameEnglish;
        Description = useHindi && !string.IsNullOrWhiteSpace(scheme.DescriptionHindi) ? scheme.DescriptionHindi! : scheme.DescriptionEnglish;
        Benefits = useHindi && !string.IsNullOrWhiteSpace(scheme.BenefitsHindi) ? scheme.BenefitsHindi! : scheme.BenefitsEnglish;
        ApplyUrl = scheme.ApplyUrl;

        var updatedAt = scheme.LastSyncedAt == default ? scheme.CreatedAt : scheme.LastSyncedAt;
        var utcUpdatedAt = updatedAt.Kind == DateTimeKind.Utc ? updatedAt : updatedAt.ToUniversalTime();
        var days = Math.Max(0, (DateTime.UtcNow.Date - utcUpdatedAt.Date).Days);
        LastUpdatedText = $"{days} {L("DaysAgo")}";
    }
}
