using BookLibrary.Model;
using Library.Data;
using Microsoft.EntityFrameworkCore;
using ReadingProgressLibrary.Model;

namespace Library.Services;

public class ReadingProgressService
{
    private readonly Dictionary<int, ReadingProgress> _progressByBookId = new();
    private readonly IDbContextFactory<LibraryDbContext> _contextFactory;

    public ReadingProgressService(IDbContextFactory<LibraryDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
        LoadProgress();
    }

    private void LoadProgress()
    {
        using var context = _contextFactory.CreateDbContext();
        context.Database.EnsureCreated();
        foreach (var progress in context.ReadingProgresses
                     .Include(item => item.Book)
                     .ThenInclude(book => book.Author)
                     .Include(item => item.Book)
                     .ThenInclude(book => book.Genre)
                     .Include(item => item.Book)
                     .ThenInclude(book => book.Publisher)
                     .AsNoTracking())
            _progressByBookId[progress.BookId] = progress;
    }

    public ReadingProgress GetForBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (_progressByBookId.TryGetValue(book.Id, out var progress))
            return progress;

        progress = new ReadingProgress(book, 0, DateTime.UtcNow);
        _progressByBookId.Add(book.Id, progress);
        using var context = _contextFactory.CreateDbContext();
        var persistentBook = context.Books.Find(book.Id);
        if (persistentBook is not null)
        {
            context.ReadingProgresses.Add(new ReadingProgress(persistentBook, 0, DateTime.UtcNow));
        }
        context.SaveChanges();
        return progress;
    }

    public bool SetPagesRead(Book book, int pagesRead)
    {
        if (pagesRead < 0 || pagesRead > book.Pages)
            return false;

        var progress = GetForBook(book);
        progress.UpdateProgress(pagesRead, DateTime.UtcNow);
        SaveProgress(progress);
        return true;
    }

    public void StartReading(Book book)
    {
        var progress = GetForBook(book);
        progress.StartReading(DateTime.UtcNow);
        SaveProgress(progress);
    }

    public void StopReading(Book book)
    {
        var progress = GetForBook(book);
        progress.StopReading(DateTime.UtcNow);
        SaveProgress(progress);
    }

    public TimeSpan GetTimeSpentReading(Book book)
    {
        var progress = GetForBook(book);
        return progress.TimeSpentReading + (progress.ReadingStartedAt is DateTime startedAt ? DateTime.UtcNow - startedAt : TimeSpan.Zero);
    }

    private void SaveProgress(ReadingProgress progress)
    {
        using var context = _contextFactory.CreateDbContext();
        var persistentProgress = context.ReadingProgresses.SingleOrDefault(item => item.BookId == progress.BookId);
        if (persistentProgress is null)
        {
            var persistentBook = context.Books.Find(progress.BookId);
            if (persistentBook is null)
                return;

            var newProgress = new ReadingProgress(persistentBook, progress.PagesRead, progress.LastUpdated)
            {
                TimeSpentReading = progress.TimeSpentReading,
                ReadingStartedAt = progress.ReadingStartedAt
            };
            context.ReadingProgresses.Add(newProgress);
        }
        else
        {
            persistentProgress.PagesRead = progress.PagesRead;
            persistentProgress.LastUpdated = progress.LastUpdated;
            persistentProgress.TimeSpentReading = progress.TimeSpentReading;
            persistentProgress.ReadingStartedAt = progress.ReadingStartedAt;
        }
        context.SaveChanges();
    }
}