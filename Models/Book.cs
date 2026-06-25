namespace AuthorsBooksApp.Models
{
    public partial class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }

        public Author Author { get; set; } = null!;

        public override string ToString() => Title;
    }
}
