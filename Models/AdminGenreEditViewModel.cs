namespace MovieAppWeb.ViewComponents
{
    public class AdminGenreEditViewModel
    {
        public int GenreId { get; set; }        // Genre ID
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(50)]
        public string Name { get; set; }        // Genre adı input için
        public List<AdminMovieViewModel> Movies { get; set; } = new List<AdminMovieViewModel>(); // Film listesi
    }
}
