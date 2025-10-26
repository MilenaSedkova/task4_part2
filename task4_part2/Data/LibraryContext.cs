using Microsoft.EntityFrameworkCore;
using task4_part2.Models;

namespace task4_part2.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {

        }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Иван", LastName = "Тургенев", DateOfBirth = new DateTime(1818, 10, 11) },
            new Author { Id = 2, Name = "Лев", LastName = "Толстой", DateOfBirth = new DateTime(1828, 10, 11) });

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Война и мир", PublishedYear = new(1840, 11, 12), AuthorId = 2 },
                new Book { Id = 2, Title = "Гранатовый браслет", PublishedYear = new(1835, 10, 11), AuthorId = 1 });
        }
    }
}