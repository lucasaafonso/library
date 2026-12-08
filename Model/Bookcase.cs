using System.Collections.ObjectModel;
using BookLibrary.Model;

namespace BookcaseLibrary.Model
{
    public class Bookcase
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ObservableCollection<Book> Books { get; set; } = new();

        public Bookcase(string name)
        {
            Name = name;
            Books = new ObservableCollection<Book>();
        }
    }
}