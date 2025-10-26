using Microsoft.AspNetCore.Mvc;
using task4_part2.DTOs;
using task4_part2.Interfaces;

namespace task4_part2.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        public class AuthorsController : Controller
        {
            private readonly IAuthorService _authorService;

            public AuthorsController(IAuthorService authorService)
            {
                _authorService = authorService;
            }
            [HttpGet]
            public async Task<ActionResult<IEnumerable<AuthorDTO>>> GetAsync()
            {
                return Ok(await _authorService.GetAllAsync());
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<AuthorDTO>> GetIdAsync(long id)
            {
                var author = await _authorService.GetByIdAsync(id);
                if (author == null)
                {
                    return NotFound();
                }
                return Ok(author);
            }

            [HttpPost]
            public async Task<ActionResult<AuthorDTO>> Post([FromBody] AuthorDTO authorDTO)
            {
                var newAuthor = await _authorService.AddAsync(authorDTO);
                return Ok(newAuthor);
            }

            [HttpPut("{id}")]
            public async Task<ActionResult> PutAsync(AuthorDTO authorDTO, int id)
            {
                if (authorDTO.Id != id)
                {
                    return BadRequest();
                }
                await _authorService.UpdateAsync(authorDTO);
                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<ActionResult> DeleteAsync(int id)
            {
                await _authorService.DeleteAsync(id);
                return NoContent();
            }
        }
}

