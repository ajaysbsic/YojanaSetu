using YojanaSetu.Mobile.ViewModels;

namespace YojanaSetu.Mobile.Views.Pages;

public partial class FavoritesPage : ContentPage
{
    private readonly FavoritesViewModel _viewModel;

    public FavoritesPage(FavoritesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
        FavoritesCollectionView.Opacity = 0;
        await FavoritesCollectionView.FadeToAsync(1, 350, Easing.CubicOut);
    }
}
