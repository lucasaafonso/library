using BookLibrary.Model;
using BookcaseLibrary.Model;
using Library.Services;

namespace Library;

public partial class BookcasePage : ContentPage
{
    private readonly BookcaseService _bookcaseService;

    public BookcasePage(BookcaseService bookcaseService)
    {
        InitializeComponent();
        _bookcaseService = bookcaseService;
        bookcasePicker.ItemsSource = _bookcaseService.Bookcases;
        bookcasePicker.ItemDisplayBinding = new Binding(nameof(Bookcase.Name));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshSelectedBookcase();
    }

    private async void OnCreateBookcaseClicked(object? sender, EventArgs e)
    {
        var name = bookcaseNameEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlertAsync("Nome obrigatório", "Informe um nome para a estante.", "OK");
            return;
        }

        var bookcase = _bookcaseService.CreateBookcase(name);
        bookcaseNameEntry.Text = string.Empty;
        bookcasePicker.SelectedItem = bookcase;
    }

    private void OnBookcaseSelected(object? sender, EventArgs e) => RefreshSelectedBookcase();

    private void RefreshSelectedBookcase()
    {
        if (bookcasePicker.SelectedItem is Bookcase bookcase)
        {
            booksList.ItemsSource = bookcase.Books;
        }
        else
        {
            booksList.ItemsSource = Array.Empty<Book>();
        }
    }

    private async void OnDetailsClicked(object? sender, EventArgs e)
    {
        if ((sender as Button)?.CommandParameter is not Book book)
            return;

        await Shell.Current.GoToAsync($"{nameof(BookDetailsPage)}?bookId={book.Id}");
    }
}