using MovieAppWeb.ViewComponents;

namespace MovieAppWeb.Models
{
    public class AdminGenresViewModel
    {
        public List<AdminGenreViewModel> Genres { get; set; }
    }

    public class AdminGenreViewModel
    {
        public int GenreId { get; set; }
        public string Name { get; set; }
        public int MovieCount { get; set; }
    }

}
