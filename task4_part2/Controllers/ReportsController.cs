using Microsoft.AspNetCore.Mvc;
using System.Data;
using task4_part2.Data;
using Microsoft.EntityFrameworkCore;
using task4_part2.DTOs;
using task4_part2.Models;
namespace task4_part2.Controllers
{
    public class ReportsController : ControllerBase
    {
        private readonly LibraryContext _context;
        public ReportsController(LibraryContext context)
        {
            _context = context; 
        }
        [HttpGet("authors-with-books-count")]
        public async Task<ActionResult<IEnumerable<AuthorsWithBooksCountDTO>>> GetAuthorsWithBooksCount()
        {
            
            var result = await _context.Authors
                        .Include(a => a.Books)
                        .Select(a => new AuthorsWithBooksCountDTO
                        {
                        AuthorName = $"{a.Name} {a.LastName}",
                        BookCount = a.Books.Count
                        })
                       .ToListAsync();

            return Ok(result);
        }
        [HttpGet("books-after-2015")]
        public async Task<ActionResult<IEnumerable<BookDTO>>> GetBooksAfter2015()
        {
            var year = new DateTime(2015, 1, 1);
            var books= await _context.Books
                .Where(b=>b.PublishedYear>year)
                .Include(b=>b.Author)
                .Select(b =>new BookDTO
                {              
                    Id = b.Id,
                    Title = b.Title,
                    PublishedYear = b.PublishedYear,
                    AuthorId = b.AuthorId,
                    AuthorName=b.Author.Name+" " + b.Author.LastName,
                })
                .ToListAsync();
            return Ok(books);
        }
        [HttpGet("search-authors")]
        public async Task<ActionResult<IEnumerable<AuthorDTO>>> SearchAuthors(string term)
        {
            if(term == null)
            {
                return BadRequest("Запрос не может быть пустым");
            }
            var authors = await _context.Authors
                .Where(b => b.Name.Contains(term) || b.LastName.Contains(term))
              .ToListAsync();
            return Ok(authors);
        }
    }
}
