using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Models
{
    public class BorrowedBook
    {
        [Key]
        public int BookId { get; set; }

        [Required] // Единствено названието е задължително
        [StringLength(20)]
        public string Title { get; set; }

        [StringLength(20)]
        public string Author { get; set; }

        [StringLength(20)]
        public string Publisher { get; set; }

        // Навигационни свойства
        public int? GenreId { get; set; }
        public Genre Genre { get; set; }

        public List<User> Users { get; set; } = new List<User>();
    }
}
