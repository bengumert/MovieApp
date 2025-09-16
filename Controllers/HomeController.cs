using Microsoft.AspNetCore.Mvc;
using MovieAppWeb.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MovieAppWeb.Data;
using MovieAppWeb.Entity;

namespace MovieAppWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieContext _context;

        public HomeController(MovieContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var model = new HomePageVİewModel
            {
                PopularMovies = _context.Movies.ToList()
            };

            return View(model);
        }

        public IActionResult About()
        {
            var turListesi = new List<Genre>
            {
                new Genre { Name = "Aksiyon" },
                new Genre { Name = "Macera" },
                new Genre { Name = "Bilim Kurgu" },
                new Genre { Name = "Gerilim" },
            };

            return View(turListesi);
        }


    }
}
