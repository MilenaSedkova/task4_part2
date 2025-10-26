using task4_part2.DTOs;
using task4_part2.Interfaces;
using task4_part2.Models;
using task4_part2.Repositories;

namespace task4_part2.Services
{
    public class AuthorService : IAuthorService 
    {
        private readonly IAuthorRepository _authorRepository;
        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }
        private AuthorDTO MapToDTOAsync(Author author)
        {
            return new AuthorDTO
            {
                Id = author.Id,
                Name = author.Name,
                LastName = author.LastName,
                DateOfBirth = author.DateOfBirth,
            };
        }

        public async Task<IEnumerable<AuthorDTO>> GetAllAsync()
        {
            var authors=await _authorRepository.GetAllAsync();
            return authors.Select(x => MapToDTOAsync(x));
        }
        public async Task<AuthorDTO?> GetByIdAsync(long id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            return author == null ? null : MapToDTOAsync(author);
        }
        public async Task<AuthorDTO?> AddAsync(AuthorDTO authorDto)
        {
            var authorEntity = new Author
            {
                Name = authorDto.Name,
                LastName = authorDto.LastName,
                DateOfBirth = authorDto.DateOfBirth,
            };
            var newAuthor = await _authorRepository.AddAsync(authorEntity);
            return MapToDTOAsync(newAuthor);
        }
        public async Task UpdateAsync(AuthorDTO authorDto)
        {
            var authorEntity = new Author()
            {
                Id = authorDto.Id,
                Name = authorDto.Name,
                LastName = authorDto.LastName,
                DateOfBirth = authorDto.DateOfBirth,
            };
           await _authorRepository.UpdateAsync(authorEntity);
        }
        public async Task DeleteAsync(long id)
        {
            if (_authorRepository.GetByIdAsync(id) != null)
            {
                await _authorRepository.DeleteAsync(id);
            }
        }
    }
}
