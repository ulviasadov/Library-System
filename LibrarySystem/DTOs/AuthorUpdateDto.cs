using LibrarySystem.Models;

namespace LibrarySystem.DTOs
{
    public class AuthorUpdateDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public List<Book> Books { get; set; } = [];
    }
}
