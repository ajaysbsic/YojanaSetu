using YojanaSetu.Mobile.ViewModels;

namespace YojanaSetu.Mobile.Views.Pages;

public partial class EligibilityPage : ContentPage
{
    public EligibilityPage(EligibilityViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
