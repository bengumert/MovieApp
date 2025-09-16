using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAppWeb.Data;
using MovieAppWeb.Entity;
using MovieAppWeb.Models;
using MovieAppWeb.ViewComponents;
using Microsoft.Data.SqlClient;

namespace MovieAppWeb.Controllers
{
    public class AdminController : Controller
    {
        private readonly MovieContext _context;
        public AdminController(MovieContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // Ham SQL örneği: Top 5 film (Title uzunluk sırası)
        [HttpGet]
        public IActionResult RawTopMovies()
        {
            var sql = "SELECT TOP 5 MovieId, Title, Description, ImageUrl FROM Movies ORDER BY LEN(Title) DESC";
            var result = _context.Movies.FromSqlRaw(sql).AsNoTracking().ToList();
            return View(result);
        }

        [HttpGet]
        public IActionResult MovieCreate()
        {
            ViewBag.Genres = _context.Genres.ToList();
            return View(new AdminEditMovieViewModel());
        }

        public IActionResult MovieUpdate(int? id)
        {
            if (id == null) 
            {
                return NotFound();
            }
            var entity = _context.Movies.Select(m=>new AdminEditMovieViewModel
            {
                MovieId = m.MovieId,
                Title = m.Title,
                ImageUrl = m.ImageUrl,
                Description = m.Description ,             
                SelectedGenres = m.Genres
            }).FirstOrDefault(m => m.MovieId == id);

            ViewBag.Genres = _context.Genres.ToList();


            if (entity == null)
            {
                return NotFound();
            }
            return View(entity);
        }

        [HttpPost]
        public IActionResult MovieUpdate(AdminEditMovieViewModel model, int[] genreIds, IFormFile? image)
        {
            var entity = _context.Movies.Include("Genres").FirstOrDefault(m=>m.MovieId == model.MovieId);

            if (entity == null)
            { 
                return NotFound();
            }
            entity.Title = model.Title;
            // Upload yeni resim varsa
            if (image != null && image.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img");
                Directory.CreateDirectory(uploads);
                var fileName = $"movie_{entity.MovieId}_{DateTime.UtcNow.Ticks}{Path.GetExtension(image.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    image.CopyTo(stream);
                }
                entity.ImageUrl = fileName;
            }
            else
            {
                entity.ImageUrl = model.ImageUrl;
            }
            entity.Description = model.Description;
            entity.Genres = genreIds.Select(id => _context.Genres.Find(id)).ToList();
            _context.SaveChanges();
            return RedirectToAction("MovieList");
        }
        public IActionResult MovieList()
        {
            return View(new AdminMoviesViewModel
            {
                Movies = _context.Movies
                .Include(m => m.Genres)
                .Select(m => new AdminMovieViewModel
                {
                    MovieId = m.MovieId,
                    Title = m.Title,
                    ImageUrl = m.ImageUrl,
                    Genres = m.Genres
                })
                .ToList() 
            });
        }

        public IActionResult GenreList()
        {
            return View(new AdminGenresViewModel
            {
                Genres = _context.Genres
                .Select(g => new AdminGenreViewModel
                {
                    GenreId = g.GenreId,
                    Name = g.Name,
                    MovieCount = g.Movies.Count
                })
                .ToList()
            });
        }

        public IActionResult GenreUpdate(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entity = _context.Genres
                .Include(g => g.Movies) // Genres ile ilişkili filmleri dahil et
                .Select(g => new AdminGenreEditViewModel
                {
                    GenreId = g.GenreId,
                    Name = g.Name,
                    Movies = g.Movies.Select(i => new AdminMovieViewModel
                    {
                        MovieId = i.MovieId,
                        Title = i.Title,
                        ImageUrl = i.ImageUrl
                    }).ToList()
                })
                .FirstOrDefault(g => g.GenreId == id);

            if (entity == null)
            {
                return NotFound();
            }

            return View(entity);
        }

        [HttpPost]
        public IActionResult GenreUpdate(AdminGenreEditViewModel model,int [] movieIds)
        {
            var entity = _context.Genres.Include("Movies").FirstOrDefault(g => g.GenreId == model.GenreId);
            if (entity == null)
            {
                return NotFound();
            }
            entity.Name = model.Name;
            foreach(var id in movieIds)
            {
                entity.Movies.Remove(entity.Movies.FirstOrDefault(m=>m.MovieId == id));
            }
            _context.SaveChanges();
            return RedirectToAction("GenreList");
        }


        [HttpPost]
        public IActionResult GenreDelete(int genreId)
        {
            var entity = _context.Genres.Find(genreId);
            if (entity != null)
            {
                _context.Genres.Remove(entity);
                _context.SaveChanges();
            }
            return RedirectToAction("GenreList");
        }

        [HttpPost]
        public IActionResult MovieDelete(int movieId)
        {
            var entity = _context.Movies.Find(movieId);
            if (entity != null)
            {
                _context.Movies.Remove(entity);
                _context.SaveChanges();
            }
            return RedirectToAction("MovieList");
        }

        public IActionResult MovieCreate(Movie m, int[] genreIds, IFormFile? image)
        {
            if (ModelState.IsValid)
            {
                m.Genres = new List<Genre>();
                foreach (var id in genreIds)
                {
                    {
                        m.Genres.Add(_context.Genres.FirstOrDefault(i => i.GenreId == id));
                    }
                }
                _context.Movies.Add(m);
                _context.SaveChanges();

                // Upload image varsa ilk kayıttan sonra MovieId hazır
                if (image != null && image.Length > 0)
                {
                    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img");
                    Directory.CreateDirectory(uploads);
                    var fileName = $"movie_{m.MovieId}_{DateTime.UtcNow.Ticks}{Path.GetExtension(image.FileName)}";
                    var filePath = Path.Combine(uploads, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        image.CopyTo(stream);
                    }
                    m.ImageUrl = fileName;
                    _context.SaveChanges();
                }
                return RedirectToAction("MovieList","Admin");
            }
            ViewBag.Genres = _context.Genres.ToList();
            return View();
        }
    }
}
