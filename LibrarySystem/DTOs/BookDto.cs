using LibrarySystem.Models;

namespace LibrarySystem.DTOs
{
    public class BookDto
    {
        public required string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Author { get; set; }
        public int Page { get; set; }
    }
}
