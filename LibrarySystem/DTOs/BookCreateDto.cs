namespace LibrarySystem.DTOs
{
    public class BookCreateDto
    {
        public required string Title { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public int Page { get; set; }
    }
}
