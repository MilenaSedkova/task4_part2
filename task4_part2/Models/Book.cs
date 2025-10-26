using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace task4_part2.Models
{
    public class Book
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Название книги обязательно")]
        public string? Title { get; set; }
        public DateTime PublishedYear { get; set; }

        [Required(ErrorMessage = "Необходимо указать автора")]
        public long AuthorId { get; set; }

        [ForeignKey("AuthorId")]
        public Author Author { get; set; }
    }
}
