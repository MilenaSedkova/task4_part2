using Microsoft.EntityFrameworkCore;
using task4_part2.Data;
using task4_part2.Interfaces;
using task4_part2.Models;

namespace task4_part2.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryContext _context;
        public AuthorRepository(LibraryContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors.ToListAsync();
        }
        public async Task<Author> AddAsync(Author author)
        {
            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
            return author;
        }
        public async Task<Author?> GetByIdAsync(long id)
        {
            return await _context.Authors.FindAsync(id);
        }
        public async Task DeleteAsync(long id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Remove(author);
                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateAsync(Author author)
        {
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
        }
    }

}
