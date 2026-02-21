using LibrarySystem.Models;

namespace LibrarySystem.DTOs
{
    public class AuthorCreateDto
    {
        public string? Name { get; set; }
        public List<Book> Books { get; set; } = [];
    }
}
