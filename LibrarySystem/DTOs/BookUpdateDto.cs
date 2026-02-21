namespace LibrarySystem.DTOs
{
    public class BookUpdateDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public int AuthorId { get; set; }
        public int Page { get; set; }
    }
}
