using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace task4_part2.Models
{
    public class Author
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Укажите имя автора")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Укажите фамилию автора")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Укажите дату рождения автора")]
        public DateTime DateOfBirth { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
