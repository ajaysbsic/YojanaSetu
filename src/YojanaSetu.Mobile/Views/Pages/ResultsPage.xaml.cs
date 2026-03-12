using YojanaSetu.Mobile.ViewModels;

namespace YojanaSetu.Mobile.Views.Pages;

public partial class ResultsPage : ContentPage, IQueryAttributable
{
    private readonly ResultsViewModel _viewModel;

    public ResultsPage(ResultsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RefreshLocalizedText();
        await _viewModel.LoadCommand.ExecuteAsync(null);
        SchemesCollectionView.Opacity = 0;
        await SchemesCollectionView.FadeToAsync(1, 350, Easing.CubicOut);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("cached", out var value) && value is string cachedValue && bool.TryParse(cachedValue, out var isCached))
        {
            _viewModel.IsCachedMode = isCached;
        }
    }
}
