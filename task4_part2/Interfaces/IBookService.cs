using task4_part2.DTOs;

namespace task4_part2.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDTO>> GetAllAsync();
        Task<BookDTO?> GetByIdAsync(int id);
        Task<BookDTO?> AddAsync(BookDTO bookDTO);

        Task UpdateAsync(BookDTO bookDTO);
        Task DeleteAsync(int id);
    }
}
