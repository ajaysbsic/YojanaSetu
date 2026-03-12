using YojanaSetu.Mobile.ViewModels;

namespace YojanaSetu.Mobile.Views.Pages;

public partial class LanguagePage : ContentPage
{
    private readonly LanguageViewModel _viewModel;

    public LanguagePage(LanguageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadFavoritesCountCommand.ExecuteAsync(null);
    }
}
