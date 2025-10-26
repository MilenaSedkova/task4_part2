using Microsoft.AspNetCore.Mvc;
using task4_part2.DTOs;
using task4_part2.Interfaces;

namespace task4_part2.Controllers
{
    
        [Route("api/[controller]")]
        [ApiController]
        public class BooksController : ControllerBase
        {
            private readonly IBookService _booksService;
            public BooksController(IBookService booksService)
            {
                _booksService = booksService;
            }

            [HttpGet]
            public async Task<ActionResult<IEnumerable<BookDTO>>> GetAsync()
            {
                return Ok(await _booksService.GetAllAsync());
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<BookDTO>> GetIdAsync(int id)
            {
                var book = await _booksService.GetByIdAsync(id);
                if (book == null)
                {
                    return NotFound();
                }
                return Ok(book);
            }

            [HttpPost]
            public async Task<ActionResult<BookDTO>> PostAsync(BookDTO bookDTO)
            {
                var newBook = await _booksService.AddAsync(bookDTO);
                return Ok(newBook);
            }

            [HttpPut("{id}")]
            public async Task<ActionResult<BookDTO>> PutAsync(BookDTO bookDTO, int id)
            {
                if (bookDTO.Id != id)
                {
                    return BadRequest();
                }
                await _booksService.UpdateAsync(bookDTO);
                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<ActionResult<BookDTO>> DeleteAsync(int id)
            {
                await _booksService.DeleteAsync(id);
                return NoContent();
            }
        }
}
