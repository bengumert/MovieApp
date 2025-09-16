using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieAppWeb.Data;
using MovieAppWeb.Entity;
using MovieAppWeb.Models;
using System.Linq;

namespace MovieAppWeb.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieContext _context;

        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        // /Movies veya /
        [HttpGet]
        public IActionResult Index()
        {
            // Index sayfasına gelenleri List sayfasına yönlendir
            return RedirectToAction("List");
        }

        // Film Listesi
        [HttpGet]
        public IActionResult List(string q, int id = 0, string? sort = null)
        {
            var movies = _context.Movies
                .Include(m => m.Genres) // tür bilgilerini de dahil et
                .AsQueryable();

            if (id != 0)
            {
                movies = movies.Where(m => m.Genres.Any(g => g.GenreId == id));
            }

            if (!string.IsNullOrEmpty(q))
            {
                movies = movies.Where(m =>
                    m.Title.ToLower().Contains(q.ToLower()) ||
                    m.Description.ToLower().Contains(q.ToLower()));
            }

            // Basit sıralama: title_asc, title_desc
            if (!string.IsNullOrWhiteSpace(sort))
            {
                switch (sort)
                {
                    case "title_asc":
                        movies = movies.OrderBy(m => m.Title);
                        break;
                    case "title_desc":
                        movies = movies.OrderByDescending(m => m.Title);
                        break;
                }
            }

            var model = new MoviesViewModel
            {
                Movies = movies.ToList()
            };

            ViewBag.SelectedGenre = id.ToString();

            return View("Movies", model); // Movies.cshtml
        }
        // Create GET
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Genres = new SelectList(_context.Genres.ToList(), "GenreId", "Name");
            return View();
        }

        // Create POST
        [HttpPost]
        public IActionResult Create(Movie model, int[] selectedGenres)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Genres = new SelectList(_context.Genres.ToList(), "GenreId", "Name");
                return View(model);
            }

            model.Genres = selectedGenres
                .Select(id => _context.Genres.Find(id)!)
                .Where(g => g != null)
                .ToList();

            _context.Movies.Add(model);
            _context.SaveChanges();
            return RedirectToAction(nameof(List));
        }

        // Edit GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Include(m => m.Genres).FirstOrDefault(m => m.MovieId == id);
            if (movie == null) return NotFound();
            ViewBag.Genres = new SelectList(_context.Genres.ToList(), "GenreId", "Name");
            return View(movie);
        }

        // Edit POST
        [HttpPost]
        public IActionResult Edit(Movie model, int[] selectedGenres)
        {
            var entity = _context.Movies.Include(m => m.Genres).FirstOrDefault(m => m.MovieId == model.MovieId);
            if (entity == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Genres = new SelectList(_context.Genres.ToList(), "GenreId", "Name");
                return View(model);
            }

            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.ImageUrl = model.ImageUrl;
            entity.Genres = selectedGenres
                .Select(id => _context.Genres.Find(id)!)
                .Where(g => g != null)
                .ToList();

            _context.SaveChanges();
            return RedirectToAction(nameof(List));
        }

        // Delete POST
        [HttpPost]
        public IActionResult Delete(int movieId)
        {
            var entity = _context.Movies.Find(movieId);
            if (entity != null)
            {
                _context.Movies.Remove(entity);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(List));
        }

        // Film Detay
        [HttpGet]
        public IActionResult Details(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Genres)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

    }
}
