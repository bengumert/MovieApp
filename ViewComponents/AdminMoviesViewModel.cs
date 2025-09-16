using MovieAppWeb.Entity;

namespace MovieAppWeb.ViewComponents
{
    // Film listesini temsil eden ViewModel (liste wrapper)
    public class AdminMoviesViewModel
    {
        public List<AdminMovieViewModel> Movies { get; set; } = new List<AdminMovieViewModel>();
    }

    // Tek bir filmi temsil eden ViewModel
    public class AdminMovieViewModel
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public List<Genre> Genres { get; set; } = new List<Genre>();
    }

    public class AdminEditMovieViewModel
    {
        public int MovieId { get; set; }
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(500)]
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        public List<Genre> SelectedGenres { get; set; } = new List<Genre>();
    }
}
