namespace YojanaSetu.Mobile;

public partial class AppShell : Shell
{
	public AppShell(Views.Pages.LanguagePage languagePage)
	{
		InitializeComponent();
		Items.Add(new ShellContent
		{
			Route = "language",
			Content = languagePage
		});

		Routing.RegisterRoute("eligibility", typeof(Views.Pages.EligibilityPage));
		Routing.RegisterRoute("home", typeof(Views.Pages.HomePage));
		Routing.RegisterRoute("results", typeof(Views.Pages.ResultsPage));
		Routing.RegisterRoute("favorites", typeof(Views.Pages.FavoritesPage));
		Routing.RegisterRoute("scheme-detail", typeof(Views.Pages.SchemeDetailPage));
	}
}
