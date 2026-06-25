using System.Collections.Generic;

namespace AuthorsBooksApp.Models
{
    public partial class Author
    {
        public Author()
        {
            Books = new HashSet<Book>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Book> Books { get; set; }

        public override string ToString() => Name;
    }
}
