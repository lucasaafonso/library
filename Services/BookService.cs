using System.Collections.ObjectModel;
using AuthorLibrary.Model;
using BookLibrary.Model;
using GenreLibrary.Model;
using Library.Data;
using Microsoft.EntityFrameworkCore;
using PublisherLibrary.Model;

namespace Library.Services;

public class BookService
{
    private readonly ObservableCollection<Book> books = new();
    private readonly IDbContextFactory<LibraryDbContext> _contextFactory;

    public ReadOnlyObservableCollection<Book> Books { get; }

    public BookService(IDbContextFactory<LibraryDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
        Books = new ReadOnlyObservableCollection<Book>(books);
        LoadBooks();
    }

    private void LoadBooks()
    {
        using var context = _contextFactory.CreateDbContext();
        context.Database.EnsureCreated();
        foreach (var book in context.Books
                     .Include(item => item.Author)
                     .Include(item => item.Genre)
                     .Include(item => item.Publisher)
                     .AsNoTracking())
            books.Add(book);
    }

    public Book CreateBook(string title, Author author, int yearPublished, Genre genre, Publisher publisher, int pages)
    {
        ValidateBook(title, pages);

        using var context = _contextFactory.CreateDbContext();
        var persistentAuthor = FindOrCreate(context.Authors, author.Name);
        var persistentGenre = FindOrCreate(context.Genres, genre.Name);
        var persistentPublisher = FindOrCreate(context.Publishers, publisher.Name);

        var book = new Book(title, persistentAuthor, yearPublished, persistentGenre, persistentPublisher, pages);
        context.Books.Add(book);
        context.SaveChanges();
        books.Add(book);
        return book;
    }

    public Book? GetBookById(int id) =>
        books.FirstOrDefault(book => book.Id == id);

    public Book? UpdateBook(Book updatedBook)
    {
        ArgumentNullException.ThrowIfNull(updatedBook);
        ValidateBook(updatedBook.Title, updatedBook.Pages);
        var existingBook = GetBookById(updatedBook.Id);
        if (existingBook is null)
            return null;

        using var context = _contextFactory.CreateDbContext();
        var persistentBook = context.Books
            .Include(item => item.Author)
            .Include(item => item.Genre)
            .Include(item => item.Publisher)
            .Single(item => item.Id == updatedBook.Id);

        persistentBook.Title = updatedBook.Title;
        persistentBook.Author = FindOrCreate(context.Authors, updatedBook.Author.Name);
        persistentBook.YearPublished = updatedBook.YearPublished;
        persistentBook.Genre = FindOrCreate(context.Genres, updatedBook.Genre.Name);
        persistentBook.Publisher = FindOrCreate(context.Publishers, updatedBook.Publisher.Name);
        persistentBook.Pages = updatedBook.Pages;
        context.SaveChanges();

        existingBook.Title = persistentBook.Title;
        existingBook.Author = persistentBook.Author;
        existingBook.YearPublished = persistentBook.YearPublished;
        existingBook.Genre = persistentBook.Genre;
        existingBook.Publisher = persistentBook.Publisher;
        existingBook.Pages = persistentBook.Pages;

        return existingBook;
    }

    public bool RemoveBook(int id)
    {
        var book = GetBookById(id);
        if (book is null)
            return false;

        using var context = _contextFactory.CreateDbContext();
        var persistentBook = context.Books.Find(id);
        if (persistentBook is null)
            return false;

        context.Books.Remove(persistentBook);
        context.SaveChanges();
        return books.Remove(book);
    }

    private static T FindOrCreate<T>(DbSet<T> set, string name)
        where T : class
    {
        if (typeof(T) == typeof(Author))
        {
            var authorSet = (DbSet<Author>)(object)set;
            return (T)(object)(authorSet.SingleOrDefault(item => item.Name == name)
                ?? new Author { Name = name });
        }
        if (typeof(T) == typeof(Genre))
        {
            var genreSet = (DbSet<Genre>)(object)set;
            return (T)(object)(genreSet.SingleOrDefault(item => item.Name == name)
                ?? new Genre { Name = name });
        }
        var publisherSet = (DbSet<Publisher>)(object)set;
        return (T)(object)(publisherSet.SingleOrDefault(item => item.Name == name)
            ?? new Publisher { Name = name });
    }

    private static void ValidateBook(string title, int pages)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        if (pages <= 0)
            throw new ArgumentOutOfRangeException(nameof(pages));
    }
}