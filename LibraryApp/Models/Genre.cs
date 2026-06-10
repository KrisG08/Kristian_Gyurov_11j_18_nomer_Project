using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Models
{
    public class Genre
    {
        [Key]
        public int GenreId { get; set; }

        [Required] // Единствено названието е задължително
        [StringLength(20)]
        public string GenreName { get; set; }

        public List<BorrowedBook> Books { get; set; } = new List<BorrowedBook>();
    }
}
