using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using task4_part2.Data;
using task4_part2.Interfaces;
using task4_part2.Models;

namespace task4_part2.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;
        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books.ToListAsync();
        }
        public async Task<Book?> GetByIdAsync(long id)
        {
            return await _context.Books.FindAsync(id);          
        }
        public async Task<Book> AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return book;
        }
        public async Task DeleteAsync(long id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book); 
            await _context.SaveChangesAsync();
        }
    }

}
