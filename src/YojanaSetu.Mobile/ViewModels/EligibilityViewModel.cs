using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using YojanaSetu.Mobile.Data.Cache;
using YojanaSetu.Mobile.Models.Api;
using YojanaSetu.Mobile.Services.Api;
using YojanaSetu.Mobile.Services.Localization;
using YojanaSetu.Mobile.Services.State;

namespace YojanaSetu.Mobile.ViewModels;

public partial class EligibilityViewModel : LocalizedViewModelBase
{
    private static readonly (string Code, string Key)[] GenderOptions =
    [
        ("Any", "OptionAny"),
        ("Male", "OptionMale"),
        ("Female", "OptionFemale")
    ];

    private static readonly (string Code, string Key)[] CategoryOptions =
    [
        ("All", "CategoryAll"),
        ("General", "CategoryGeneral"),
        ("OBC", "CategoryOBC"),
        ("SC", "CategorySC"),
        ("ST", "CategoryST"),
        ("EWS", "CategoryEWS")
    ];

    private static readonly (string Code, string Key)[] StateOptions =
    [
        ("All", "StateAll"),
        ("Andhra Pradesh", "StateAndhraPradesh"),
        ("Bihar", "StateBihar"),
        ("Delhi", "StateDelhi"),
        ("Gujarat", "StateGujarat"),
        ("Karnataka", "StateKarnataka"),
        ("Maharashtra", "StateMaharashtra"),
        ("Rajasthan", "StateRajasthan"),
        ("Tamil Nadu", "StateTamilNadu"),
        ("Uttar Pradesh", "StateUttarPradesh")
    ];

    private readonly ISchemeService _schemeService;
    private readonly ISchemeCacheRepository _cacheRepository;
    private readonly IResultsStateStore _resultsStateStore;
    private readonly ILogger<EligibilityViewModel> _logger;

    [ObservableProperty]
    private int currentStep = 1;

    [ObservableProperty]
    private string age = string.Empty;

    [ObservableProperty]
    private string income = string.Empty;

    [ObservableProperty]
    private string selectedGender = string.Empty;

    [ObservableProperty]
    private string selectedCategory = string.Empty;

    [ObservableProperty]
    private string selectedState = string.Empty;

    [ObservableProperty]
    private bool isFarmer;

    [ObservableProperty]
    private bool isStudent;

    [ObservableProperty]
    private bool isDisabled;

    [ObservableProperty]
    private bool isBusinessOwner;

    [ObservableProperty]
    private string validationMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public EligibilityViewModel(
        ILocalizationService localizationService,
        ISchemeService schemeService,
        ISchemeCacheRepository cacheRepository,
        IResultsStateStore resultsStateStore,
        ILogger<EligibilityViewModel> logger)
        : base(localizationService)
    {
        _schemeService = schemeService;
        _cacheRepository = cacheRepository;
        _resultsStateStore = resultsStateStore;
        _logger = logger;

        SelectedGender = GetLocalizedOptionLabel(GenderOptions, "Any");
        SelectedCategory = GetLocalizedOptionLabel(CategoryOptions, "All");
        SelectedState = GetLocalizedOptionLabel(StateOptions, "All");
    }

    public int TotalSteps => 5;
    public double Progress => (double)CurrentStep / TotalSteps;

    public bool IsStep1 => CurrentStep == 1;
    public bool IsStep2 => CurrentStep == 2;
    public bool IsStep3 => CurrentStep == 3;
    public bool IsStep4 => CurrentStep == 4;
    public bool IsStep5 => CurrentStep == 5;

    public bool CanGoBack => CurrentStep > 1;
    public bool IsLastStep => CurrentStep == TotalSteps;

    public IReadOnlyList<string> Genders => GenderOptions.Select(option => L(option.Key)).ToArray();
    public IReadOnlyList<string> Categories => CategoryOptions.Select(option => L(option.Key)).ToArray();
    public IReadOnlyList<string> States => StateOptions.Select(option => L(option.Key)).ToArray();

    public string Title => L("EligibilityTitle");
    public string StepText => $"{L("Step")} {CurrentStep} {L("Of")} {TotalSteps}";
    public string AgeLabel => L("Age");
    public string IncomeLabel => L("Income");
    public string GenderLabel => L("Gender");
    public string CategoryLabel => L("Category");
    public string StateLabel => L("State");
    public string FarmerLabel => L("Farmer");
    public string StudentLabel => L("Student");
    public string DisabledLabel => L("Disabled");
    public string BusinessOwnerLabel => L("BusinessOwner");
    public string NextText => L("Next");
    public string BackText => L("Back");
    public string SubmitText => L("MatchSchemes");
    public string LoadingText => L("FindingSchemes");

    partial void OnCurrentStepChanged(int value)
    {
        OnPropertyChanged(nameof(IsStep1));
        OnPropertyChanged(nameof(IsStep2));
        OnPropertyChanged(nameof(IsStep3));
        OnPropertyChanged(nameof(IsStep4));
        OnPropertyChanged(nameof(IsStep5));
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(IsLastStep));
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(StepText));
    }

    [RelayCommand]
    private void NextStep()
    {
        if (!ValidateCurrentStep())
        {
            ValidationMessage = L("ValidationError");
            return;
        }

        ValidationMessage = string.Empty;
        CurrentStep++;
    }

    [RelayCommand]
    private void PreviousStep()
    {
        if (CurrentStep > 1)
        {
            CurrentStep--;
            ValidationMessage = string.Empty;
        }
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (!ValidateCurrentStep())
        {
            ValidationMessage = L("ValidationError");
            return;
        }

        try
        {
            IsBusy = true;
            ValidationMessage = string.Empty;

            var request = new MatchSchemesRequest
            {
                Age = int.Parse(Age),
                Income = decimal.Parse(Income),
                Gender = GetOptionCodeFromLabel(GenderOptions, SelectedGender, "Any"),
                Category = GetOptionCodeFromLabel(CategoryOptions, SelectedCategory, "All"),
                State = GetOptionCodeFromLabel(StateOptions, SelectedState, "All"),
                IsFarmer = IsFarmer,
                IsStudent = IsStudent,
                IsDisabled = IsDisabled,
                IsBusinessOwner = IsBusinessOwner
            };

            _logger.LogInformation(
                "Find Schemes clicked. Request: age={Age}, income={Income}, gender={Gender}, category={Category}, state={State}, farmer={IsFarmer}, student={IsStudent}, disabled={IsDisabled}, business={IsBusinessOwner}",
                request.Age,
                request.Income,
                request.Gender,
                request.Category,
                request.State,
                request.IsFarmer,
                request.IsStudent,
                request.IsDisabled,
                request.IsBusinessOwner);

            Debug.WriteLine($"[YojanaSetu] FindSchemes clicked: age={request.Age}, income={request.Income}, gender={request.Gender}, category={request.Category}, state={request.State}");

            var eligibleResults = await _schemeService.GetEligibleSchemesAsync(request);
            var matchScores = eligibleResults.ToDictionary(item => item.SchemeId, item => item.MatchScore);

            var schemes = new List<SchemeDto>();
            if (eligibleResults.Count > 0)
            {
                var catalog = await _schemeService.GetSchemesAsync();
                var catalogMap = catalog.ToDictionary(s => s.Id, s => s);

                foreach (var eligible in eligibleResults)
                {
                    if (catalogMap.TryGetValue(eligible.SchemeId, out var scheme))
                    {
                        schemes.Add(scheme);
                        continue;
                    }

                    schemes.Add(new SchemeDto
                    {
                        Id = eligible.SchemeId,
                        NameEnglish = eligible.SchemeName,
                        DescriptionEnglish = eligible.WhyEligible,
                        BenefitsEnglish = eligible.WhyEligible,
                        ApplyUrl = eligible.ApplyUrl,
                        CreatedAt = DateTime.UtcNow,
                        LastSyncedAt = DateTime.UtcNow
                    });
                }
            }

            if (schemes.Count == 0)
            {
                _logger.LogInformation("No local matches returned; querying official schemes endpoint");
                ValidationMessage = L("SearchingOfficial");

                var officialSchemes = await _schemeService.GetOfficialSchemesAsync(request);
                if (officialSchemes.Count > 0)
                {
                    schemes = officialSchemes.ToList();
                    _resultsStateStore.StatusMessage = L("OfficialResultsMode");
                    matchScores = new Dictionary<Guid, int>();
                }
                else
                {
                    _resultsStateStore.StatusMessage = string.Empty;
                }
            }
            else
            {
                _resultsStateStore.StatusMessage = string.Empty;
            }

            _resultsStateStore.CurrentResults = schemes;
            _resultsStateStore.MatchScores = matchScores;
            await _cacheRepository.SaveMatchedSchemesAsync(schemes);
            await _cacheRepository.SaveLastEligibilityResultsAsync(schemes, matchScores);

            await Shell.Current.GoToAsync("results");
        }
        catch
        {
            var cached = await _cacheRepository.GetLastEligibilityResultsAsync();
            _resultsStateStore.CurrentResults = cached.Schemes;
            _resultsStateStore.MatchScores = cached.MatchScores;
            _resultsStateStore.StatusMessage = string.Empty;
            await Shell.Current.GoToAsync("results?cached=true");
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected override void OnLanguageChanged()
    {
        var genderCode = GetOptionCodeFromLabel(GenderOptions, SelectedGender, "Any");
        var categoryCode = GetOptionCodeFromLabel(CategoryOptions, SelectedCategory, "All");
        var stateCode = GetOptionCodeFromLabel(StateOptions, SelectedState, "All");

        SelectedGender = GetLocalizedOptionLabel(GenderOptions, genderCode);
        SelectedCategory = GetLocalizedOptionLabel(CategoryOptions, categoryCode);
        SelectedState = GetLocalizedOptionLabel(StateOptions, stateCode);

        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(StepText));
        OnPropertyChanged(nameof(AgeLabel));
        OnPropertyChanged(nameof(IncomeLabel));
        OnPropertyChanged(nameof(GenderLabel));
        OnPropertyChanged(nameof(CategoryLabel));
        OnPropertyChanged(nameof(StateLabel));
        OnPropertyChanged(nameof(FarmerLabel));
        OnPropertyChanged(nameof(StudentLabel));
        OnPropertyChanged(nameof(DisabledLabel));
        OnPropertyChanged(nameof(BusinessOwnerLabel));
        OnPropertyChanged(nameof(NextText));
        OnPropertyChanged(nameof(BackText));
        OnPropertyChanged(nameof(SubmitText));
        OnPropertyChanged(nameof(LoadingText));
        OnPropertyChanged(nameof(Genders));
        OnPropertyChanged(nameof(Categories));
        OnPropertyChanged(nameof(States));
    }

    private bool ValidateCurrentStep()
    {
        return CurrentStep switch
        {
            1 => int.TryParse(Age, out var age) && age is >= 0 and <= 120
                && decimal.TryParse(Income, out var income) && income >= 0,
            2 => !string.IsNullOrWhiteSpace(SelectedGender)
                && !string.IsNullOrWhiteSpace(SelectedCategory)
                && !string.IsNullOrWhiteSpace(SelectedState),
            _ => true
        };
    }

    private string GetLocalizedOptionLabel((string Code, string Key)[] options, string code)
    {
        var option = options.FirstOrDefault(item => item.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        return string.IsNullOrWhiteSpace(option.Code) ? code : L(option.Key);
    }

    private string GetOptionCodeFromLabel((string Code, string Key)[] options, string selectedLabel, string fallbackCode)
    {
        if (string.IsNullOrWhiteSpace(selectedLabel))
        {
            return fallbackCode;
        }

        var matched = options.FirstOrDefault(option =>
            selectedLabel.Equals(option.Code, StringComparison.OrdinalIgnoreCase)
            || selectedLabel.Equals(L(option.Key), StringComparison.OrdinalIgnoreCase));

        return string.IsNullOrWhiteSpace(matched.Code) ? fallbackCode : matched.Code;
    }
}
