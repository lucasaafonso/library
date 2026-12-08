namespace Library;

public partial class AppShell : Shell
{
	public AppShell(MainPage mainPage, BookcasePage bookcasePage)
	{
		InitializeComponent();

		var booksTab = new Tab { Title = "Livros", Route = "BooksTab" };
		booksTab.Items.Add(new ShellContent
		{
			Title = "Livros",
			Route = nameof(MainPage),
			Content = mainPage
		});

		var bookcasesTab = new Tab { Title = "Estantes", Route = "BookcasesTab" };
		bookcasesTab.Items.Add(new ShellContent
		{
			Title = "Estantes",
			Route = nameof(BookcasePage),
			Content = bookcasePage
		});

		var tabBar = new TabBar();
		tabBar.Items.Add(booksTab);
		tabBar.Items.Add(bookcasesTab);
		Items.Add(tabBar);

		Routing.RegisterRoute(nameof(BookFormPage), typeof(BookFormPage));
		Routing.RegisterRoute(nameof(BookDetailsPage), typeof(BookDetailsPage));
	}
}
