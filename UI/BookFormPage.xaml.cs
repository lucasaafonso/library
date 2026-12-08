using System.Collections.ObjectModel;
using AuthorLibrary.Model;
using BookLibrary.Model;
using BookcaseLibrary.Model;
using GenreLibrary.Model;
using Library.Services;
using PublisherLibrary.Model;

namespace Library;

public partial class BookFormPage : ContentPage
{
    private readonly BookService _bookService;
    private readonly BookcaseService _bookcaseService;
    private readonly ObservableCollection<BookcaseChoice> _bookcaseChoices = new();
    private Book? _editingBook;

    public BookFormPage(BookService bookService, BookcaseService bookcaseService)
    {
        InitializeComponent();
        _bookService = bookService;
        _bookcaseService = bookcaseService;
        LoadBookcaseChoices();
        bookcasesList.ItemsSource = _bookcaseChoices;
    }

    public void PrepareForCreate()
    {
        _editingBook = null;
        headingLabel.Text = "Novo livro";
        titleEntry.Text = string.Empty;
        authorEntry.Text = string.Empty;
        yearEntry.Text = string.Empty;
        genreEntry.Text = string.Empty;
        publisherEntry.Text = string.Empty;
        pagesEntry.Text = string.Empty;
        LoadBookcaseChoices();
    }

    public void PrepareForEdit(Book book)
    {
        _editingBook = book;
        headingLabel.Text = "Editar livro";
        titleEntry.Text = book.Title;
        authorEntry.Text = book.Author.Name;
        yearEntry.Text = book.YearPublished == 0 ? string.Empty : book.YearPublished.ToString();
        genreEntry.Text = book.Genre.Name;
        publisherEntry.Text = book.Publisher.Name;
        pagesEntry.Text = book.Pages.ToString();

        LoadBookcaseChoices(_bookcaseService.GetBookcasesForBook(book));
    }

    private void LoadBookcaseChoices(IReadOnlyCollection<Bookcase>? selectedBookcases = null)
    {
        var selected = selectedBookcases is null
            ? new HashSet<Bookcase>()
            : new HashSet<Bookcase>(selectedBookcases);

        _bookcaseChoices.Clear();
        foreach (var bookcase in _bookcaseService.Bookcases)
            _bookcaseChoices.Add(new BookcaseChoice(bookcase.Name, bookcase) { IsSelected = selected.Contains(bookcase) });
    }

    private async void OnCreateBookcaseClicked(object? sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("Nova estante", "Informe um nome para a estante.");
        if (string.IsNullOrWhiteSpace(name))
            return;

        _bookcaseChoices.Add(new BookcaseChoice(name.Trim(), null) { IsSelected = true });
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        var title = titleEntry.Text?.Trim() ?? string.Empty;
        var authorName = authorEntry.Text?.Trim() ?? string.Empty;
        var genreName = genreEntry.Text?.Trim() ?? string.Empty;
        var publisherName = publisherEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(authorName) ||
            string.IsNullOrWhiteSpace(genreName) || string.IsNullOrWhiteSpace(publisherName) ||
            !int.TryParse(pagesEntry.Text, out var pages) || pages <= 0)
        {
            await DisplayAlertAsync("Dados inválidos", "Informe título, autor, gênero, editora e uma quantidade de páginas maior que zero.", "OK");
            return;
        }

        var year = 0;
        if (!string.IsNullOrWhiteSpace(yearEntry.Text) && !int.TryParse(yearEntry.Text, out year))
        {
            await DisplayAlertAsync("Dados inválidos", "Informe um ano válido ou deixe o campo em branco.", "OK");
            return;
        }

        var author = new Author { Name = authorName };
        var genre = new Genre { Name = genreName };
        var publisher = new Publisher { Name = publisherName };
        Book book;

        if (_editingBook is null)
        {
            book = _bookService.CreateBook(title, author, year, genre, publisher, pages);
        }
        else
        {
            var updatedBook = new Book(title, author, year, genre, publisher, pages) { Id = _editingBook.Id };
            book = _bookService.UpdateBook(updatedBook) ?? _editingBook;
        }

        var selectedBookcases = _bookcaseChoices
            .Where(choice => choice.IsSelected)
            .Select(choice => choice.Bookcase ?? _bookcaseService.CreateBookcase(choice.Name))
            .ToList();
        _bookcaseService.SetBookcases(book, selectedBookcases);
        await Shell.Current.Navigation.PopModalAsync();
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.Navigation.PopModalAsync();
    }

    private sealed class BookcaseChoice
    {
        public BookcaseChoice(string name, Bookcase? bookcase)
        {
            Name = name;
            Bookcase = bookcase;
        }

        public string Name { get; }
        public Bookcase? Bookcase { get; }
        public bool IsSelected { get; set; }
    }
}