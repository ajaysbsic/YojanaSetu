using YojanaSetu.Mobile.ViewModels;

namespace YojanaSetu.Mobile.Views.Pages;

public partial class SchemeDetailPage : ContentPage, IQueryAttributable
{
    private readonly SchemeDetailViewModel _viewModel;

    public SchemeDetailPage(SchemeDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("schemeId", out var value) && value is string idText && Guid.TryParse(idText, out var id))
        {
            await _viewModel.LoadAsync(id);
        }
    }
}
