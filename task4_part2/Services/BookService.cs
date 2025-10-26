using System.Runtime.CompilerServices;
using task4_part2.DTOs;
using task4_part2.Interfaces;
using task4_part2.Models;
using task4_part2.Repositories;

namespace task4_part2.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }
        private BookDTO MapToDTOAsync(Book books)
        {
            return new BookDTO
            {
                Id = books.Id,
                Title = books.Title,
                PublishedYear = books.PublishedYear,
                AuthorId = books.AuthorId,
            };
        }
        public async Task<IEnumerable<BookDTO?>> GetAllAsync()
        {
            var authors = await _bookRepository.GetAllAsync();
            return authors.Select(x => MapToDTOAsync(x));
        }
        public async Task<BookDTO?> GetByIdAsync(int id)
        {
            var book =  await _bookRepository.GetByIdAsync(id);
            return book == null ? null : MapToDTOAsync(book);
        }
        public async Task<BookDTO> AddAsync(BookDTO bookDTO)
        {
            var bookEntity = new Book
            {
                Title = bookDTO.Title,
                PublishedYear = bookDTO.PublishedYear,
                AuthorId = bookDTO.AuthorId,
            };
            var newBook = await _bookRepository.AddAsync(bookEntity);
            return MapToDTOAsync(newBook);

        }
        public async Task UpdateAsync(BookDTO bookDTO)
        {
            var bookEntity = new Book
            {
                Id = bookDTO.Id,
                Title = bookDTO.Title,
                PublishedYear = bookDTO.PublishedYear,
                AuthorId = bookDTO.AuthorId,
            };
            await _bookRepository.UpdateAsync(bookEntity);
        }
        public async Task DeleteAsync(int id)
        {
            if (_bookRepository.GetByIdAsync != null)
            {
                await _bookRepository.DeleteAsync(id);
            }
        }
    }
}
