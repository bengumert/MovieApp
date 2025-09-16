using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieAppWeb.Entity
{
    public class Genre
    {
        public int GenreId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        // Çoğa-çok ilişki için Movies koleksiyonu
        public List<Movie> Movies { get; set; } = new List<Movie>();    }
}
