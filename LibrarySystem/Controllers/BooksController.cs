using LibrarySystem.Data;
using LibrarySystem.DTOs;
using LibrarySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public BooksController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _dbContext.Books
                .Include(b => b.Author)
                .ToListAsync();

            if (books.Count == 0) return NotFound();

            var data = books.Select(b => new BookDto
            {
                Title = b.Title,
                Author = b.Author?.Name ?? "unknown",
                Description = b.Description,
                Page = b.Page,
            });

            return Ok(data);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)
        {
            var book = await _dbContext.Books
                .Where(b => b.Id == id)
                .Select(b => new BookDto
                {
                    Title = b.Title,
                    Author = b.Author != null ? b.Author.Name : "unknown",
                    Description = b.Description != null ? b.Description : "Not any description for this book.",
                    Page = b.Page,
                })
                .SingleOrDefaultAsync();

            if (book is null) return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Add(BookCreateDto book)
        {
            if (book is null) return BadRequest();

            var author = await _dbContext.Authors.SingleOrDefaultAsync(a => a.Id == book.AuthorId);

            if (author is null) return BadRequest();

            var entity = new Book
            {
                Title = book.Title,
                Description = book.Description,
                AuthorId = book.AuthorId,
                Page = book.Page
            };

            await _dbContext.Books.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(BookUpdateDto book)
        {
            if (book is null) return BadRequest();

            var entity = await _dbContext.Books.SingleOrDefaultAsync(b => b.Id == book.Id);

            if (entity is null) return BadRequest($"Book with {book.Id} Id is not exist!");

            entity.Id = book.Id;
            entity.Title = book.Title;
            entity.Description = book.Description != null ? book.Description : "Not any description for this book.";
            entity.AuthorId = book.AuthorId;
            entity.Page = book.Page;

            _dbContext.Books.Update(entity);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }
    }
}
