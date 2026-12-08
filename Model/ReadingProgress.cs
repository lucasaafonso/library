using BookLibrary.Model;

namespace ReadingProgressLibrary.Model
{
    public class ReadingProgress
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int PagesRead { get; set; }
        public DateTime LastUpdated { get; set; }
        public TimeSpan TimeSpentReading { get; set; }
        public DateTime? ReadingStartedAt { get; set; }
        public bool IsReading => ReadingStartedAt.HasValue;

        public ReadingProgress()
        {
        }

        public ReadingProgress(Book book, int pagesRead, DateTime lastUpdated)
        {
            Book = book;
            BookId = book.Id;
            PagesRead = pagesRead;
            LastUpdated = lastUpdated;
        }

        public void UpdateProgress(int pagesRead, DateTime lastUpdated)
        {
            PagesRead = pagesRead;
            LastUpdated = lastUpdated;
        }

        public double GetProgressPercentage()
        {
            if (Book == null || Book.Pages == 0)
            {
                return 0;
            }
            return (double)PagesRead / Book.Pages * 100;
        }

        public void AddTimeSpentReading(TimeSpan timeSpent)
        {
            TimeSpentReading += timeSpent;
        }

        public void StartReading(DateTime startedAt)
        {
            ReadingStartedAt ??= startedAt;
        }

        public void StopReading(DateTime stoppedAt)
        {
            if (ReadingStartedAt is not DateTime startedAt)
                return;

            AddTimeSpentReading(stoppedAt - startedAt);
            ReadingStartedAt = null;
        }
    }
}