using AuthorLibrary.Model;
using GenreLibrary.Model;
using PublisherLibrary.Model;

namespace BookLibrary.Model
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
        public int YearPublished { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; } = null!;
        public int Pages { get; set; }

        public Book()
        {
        }

        public Book(string title, Author author, int yearPublished, Genre genre, Publisher publisher, int pages)
        {
            Title = title;
            Author = author;
            YearPublished = yearPublished;
            Genre = genre;
            Publisher = publisher;
            Pages = pages;
        }
    }
}
