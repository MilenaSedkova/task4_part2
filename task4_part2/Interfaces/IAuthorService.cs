using task4_part2.DTOs;

namespace task4_part2.Interfaces
{
    public interface IAuthorService
    {
       Task <IEnumerable<AuthorDTO>> GetAllAsync();
        Task<AuthorDTO?> GetByIdAsync (long id);
        Task<AuthorDTO?> AddAsync(AuthorDTO authorDTO);
        Task UpdateAsync(AuthorDTO authorDTO);
        Task DeleteAsync(long id);
    }
}
