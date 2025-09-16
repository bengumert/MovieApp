using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieAppWeb.Entity
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Required]
        [StringLength(500)]
        [MovieAppWeb.Validation.NoForbiddenWords("test", "dummy")]
        public string Title { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        [StringLength(255)]
        public string ImageUrl { get; set; }

        // Çoğa-çok ilişki için Genres koleksiyonu
        public List<Genre> Genres { get; set; } = new List<Genre>();
    }
}
