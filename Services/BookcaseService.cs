using System.Collections.ObjectModel;
using BookLibrary.Model;
using BookcaseLibrary.Model;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Services;

public class BookcaseService
{
    private readonly ObservableCollection<Bookcase> _bookcases = new();
    private readonly IDbContextFactory<LibraryDbContext> _contextFactory;

    public ReadOnlyObservableCollection<Bookcase> Bookcases { get; }

    public BookcaseService(IDbContextFactory<LibraryDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
        Bookcases = new ReadOnlyObservableCollection<Bookcase>(_bookcases);
        LoadBookcases();
    }

    private void LoadBookcases()
    {
        using var context = _contextFactory.CreateDbContext();
        context.Database.EnsureCreated();
        foreach (var bookcase in context.Bookcases
                     .Include(item => item.Books)
                     .ThenInclude(book => book.Author)
                     .Include(item => item.Books)
                     .ThenInclude(book => book.Genre)
                     .Include(item => item.Books)
                     .ThenInclude(book => book.Publisher)
                     .AsNoTracking())
            _bookcases.Add(bookcase);
    }

    public Bookcase CreateBookcase(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        using var context = _contextFactory.CreateDbContext();
        var bookcase = new Bookcase(name.Trim());
        context.Bookcases.Add(bookcase);
        context.SaveChanges();
        _bookcases.Add(bookcase);
        return bookcase;
    }

    public IReadOnlyList<Bookcase> GetBookcasesForBook(Book book) =>
        _bookcases.Where(bookcase => bookcase.Books.Contains(book)).ToList();

    public void SetBookcases(Book book, IEnumerable<Bookcase> bookcases)
    {
        ArgumentNullException.ThrowIfNull(book);
        ArgumentNullException.ThrowIfNull(bookcases);

        var selectedBookcases = new HashSet<Bookcase>(bookcases.Where(_bookcases.Contains));
        using var context = _contextFactory.CreateDbContext();
        var persistentBook = context.Books
            .Include(item => item.Author)
            .Include(item => item.Genre)
            .Include(item => item.Publisher)
            .Single(item => item.Id == book.Id);
        var persistentBookcases = context.Bookcases
            .Include(item => item.Books)
            .Where(item => selectedBookcases.Select(selected => selected.Id).Contains(item.Id)
                || item.Books.Any(itemBook => itemBook.Id == book.Id))
            .ToList();

        foreach (var bookcase in persistentBookcases)
        {
            var isSelected = selectedBookcases.Any(selected => selected.Id == bookcase.Id);
            var containsBook = bookcase.Books.Any(item => item.Id == persistentBook.Id);
            if (isSelected && !containsBook)
                bookcase.Books.Add(persistentBook);
            else if (!isSelected && containsBook)
                bookcase.Books.Remove(persistentBook);
        }
        context.SaveChanges();

        foreach (var bookcase in _bookcases)
        {
            if (selectedBookcases.Contains(bookcase))
            {
                if (!bookcase.Books.Contains(book))
                    bookcase.Books.Add(book);
            }
            else
                bookcase.Books.Remove(book);
        }
    }
}