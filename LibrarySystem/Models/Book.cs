namespace LibrarySystem.Models
{
    public class Book : BaseEntity
    {
        public required string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
        public int Page { get; set; }
    }
}
