using LibrarySystem.Data;
using LibrarySystem.DTOs;
using LibrarySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public AuthorsController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll ()
        {
            var authors = await _dbContext.Authors.ToListAsync();

            if (authors is null) return NotFound();

            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById (int id)
        {
            var author = await _dbContext.Authors.SingleOrDefaultAsync(a => a.Id == id);

            if (author is null) return NotFound();

            return Ok(author);
        }

        [HttpPost]
        public async Task<IActionResult> Create (AuthorCreateDto authorDto)
        {
            if (authorDto is null) return BadRequest();

            var author = new Author
            {
                Name = authorDto.Name,
                Books = authorDto.Books,
            };

            await _dbContext.Authors.AddAsync(author);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update (AuthorUpdateDto authorUpdateDto)
        {
            if(authorUpdateDto is null) return BadRequest();

            var author = await _dbContext.Authors.SingleOrDefaultAsync(a => a.Id == authorUpdateDto.Id);

            if (author is null) return BadRequest();

            author.Id = authorUpdateDto.Id;
            author.Name = authorUpdateDto.Name;
            author.Books = authorUpdateDto.Books;

            _dbContext.Authors.Update(author);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete (int id)
        {
            var author = await _dbContext.Authors.SingleOrDefaultAsync(a => a.Id == id);

            if(author is null) return NotFound();

            _dbContext.Authors.Remove(author);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }
    }
}
