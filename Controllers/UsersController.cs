using Microsoft.AspNetCore.Mvc;
using MovieAppWeb.Data;
using MovieAppWeb.Entity;
using MovieAppWeb.Models;
using System.Security.Cryptography;
using System.Text;

namespace MovieAppWeb.Controllers
{
    public class UsersController : Controller
    {
        private readonly MovieContext _context;
        public UsersController(MovieContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserCreateViewModel());
        }

        [HttpPost]
        public IActionResult Create(UserCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = ComputeSha256(model.Password)
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("List");
        }

        [HttpGet]
        public IActionResult List()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        private static string ComputeSha256(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}



