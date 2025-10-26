using task4_part2.Models;
namespace task4_part2.Interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(long id);
        Task<Book> AddAsync(Book book);
        Task UpdateAsync(Book id);
        Task DeleteAsync(long id);
    }
}
