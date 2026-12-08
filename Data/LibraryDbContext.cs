using AuthorLibrary.Model;
using BookcaseLibrary.Model;
using BookLibrary.Model;
using GenreLibrary.Model;
using Microsoft.EntityFrameworkCore;
using PublisherLibrary.Model;
using ReadingProgressLibrary.Model;

namespace Library.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Bookcase> Bookcases => Set<Bookcase>();
    public DbSet<ReadingProgress> ReadingProgresses => Set<ReadingProgress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasOne(book => book.Author)
            .WithMany()
            .HasForeignKey(book => book.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Book>()
            .HasOne(book => book.Genre)
            .WithMany()
            .HasForeignKey(book => book.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Book>()
            .HasOne(book => book.Publisher)
            .WithMany()
            .HasForeignKey(book => book.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReadingProgress>()
            .HasIndex(progress => progress.BookId)
            .IsUnique();

        modelBuilder.Entity<ReadingProgress>()
            .HasOne(progress => progress.Book)
            .WithOne()
            .HasForeignKey<ReadingProgress>(progress => progress.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Bookcase>()
            .HasMany(bookcase => bookcase.Books)
            .WithMany();
    }
}
