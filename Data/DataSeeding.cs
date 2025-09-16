using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Collections.Generic;
using MovieAppWeb.Entity;
using Microsoft.EntityFrameworkCore;

namespace MovieAppWeb.Data
{
    public static class DataSeeding
    {
        public static void Seed(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

            // Veritabanı yoksa migration uygula
            context.Database.Migrate();

            // ---------------------
            // GENRES
            // ---------------------
            var genres = new List<Genre>
            {
                new Genre { Name = "Aksiyon" },      // index 0
                new Genre { Name = "Macera" },       // index 1
                new Genre { Name = "Bilim Kurgu" },  // index 2
                new Genre { Name = "Gerilim" }       // index 3
            };

            if (!context.Genres.Any())
            {
                context.Genres.AddRange(genres);
                context.SaveChanges();
            }

            // Türleri veritabanından al ve sayısını kontrol et
            var fetchedGenres = context.Genres.ToList();
            if (fetchedGenres.Count < 4)
            {
                // Yeterli tür yoksa işlemi durdur.
                return;
            }

            // ---------------------
            // MOVIES
            // ---------------------
            var movies = new List<Movie>
            {
                new Movie
                {
                    Title = "Jiu Jitsu",
                    Description = "Every six years, an ancient order of jiu-jitsu fighters joins forces to battle a vicious alien invader.",
                    ImageUrl = "1.jpg",
                    Genres = new List<Genre> { fetchedGenres[0] }
                },
                new Movie
                {
                    Title = "Mad Max: Fury Road",
                    Description = "A woman rebels against a tyrannical ruler in a post-apocalyptic desert...",
                    ImageUrl = "2.jpg",
                    Genres = new List<Genre> { fetchedGenres[0], fetchedGenres[1] }
                },
                new Movie
                {
                    Title = "Pirates of the Caribbean",
                    Description = "Captain Jack Sparrow sets out to reclaim his ship...",
                    ImageUrl = "3.jpg",
                    Genres = new List<Genre> { fetchedGenres[1] }
                },
                new Movie
                {
                    Title = "Tenet",
                    Description = "A secret agent embarks on a mission to prevent a future war...",
                    ImageUrl = "4.jpg",
                    Genres = new List<Genre> { fetchedGenres[2], fetchedGenres[0] }
                },
                new Movie
                {
                    Title = "The Matrix",
                    Description = "A computer programmer discovers a hidden reality...",
                    ImageUrl = "5.jpg",
                    Genres = new List<Genre> { fetchedGenres[2], fetchedGenres[0] }
                },
                new Movie
                {
                    Title = "Se7en",
                    Description = "Two detectives hunt a serial killer who uses the seven deadly sins...",
                    ImageUrl = "6.jpg",
                    Genres = new List<Genre> { fetchedGenres[3] }
                }
            };

            if (!context.Movies.Any())
            {
                context.Movies.AddRange(movies);
                context.SaveChanges();
            }

            // Movies nesnelerini tekrar al (ID garantisi için)
            var jiuJitsu = context.Movies.FirstOrDefault(m => m.Title == "Jiu Jitsu");
            var tenet = context.Movies.FirstOrDefault(m => m.Title == "Tenet");
            var matrix = context.Movies.FirstOrDefault(m => m.Title == "The Matrix");

            // ---------------------
            // USERS & PERSONS
            // ---------------------
            var users = new List<User>
            {
                new User
                {
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = "hashedpassword1",
                    ImageUrl = "user1.jpg",
                    Persons = new Person
                    {
                        Name = "Admin Person",
                        ImageUrl = "person1.jpg",
                        HomePage = "https://adminhome.com",
                        Biography = "Admin olarak tüm sistemi yönetir.",
                        Imdb = "https://imdb.com/name/nm0000001/",
                        PlaceOfBirth = "Istanbul"
                    }
                },
                new User
                {
                    Username = "johndoe",
                    Email = "johndoe@example.com",
                    PasswordHash = "hashedpassword2",
                    ImageUrl = "user2.jpg",
                    Persons = new Person
                    {
                        Name = "John Doe",
                        ImageUrl = "person2.jpg",
                        HomePage = "https://johndoe.com",
                        Biography = "Yetenekli bir oyuncu.",
                        Imdb = "https://imdb.com/name/nm0000002/",
                        PlaceOfBirth = "Ankara"
                    }
                }
            };

            if (!context.Users.Any())
            {
                context.Users.AddRange(users);
                context.SaveChanges();
            }

            // Persons nesnelerini al
            var adminPerson = context.People.FirstOrDefault(p => p.Name == "Admin Person");
            var johnDoe = context.People.FirstOrDefault(p => p.Name == "John Doe");

            // ---------------------
            // CREWS
            // ---------------------
            if (jiuJitsu != null && tenet != null && adminPerson != null && johnDoe != null && !context.Crews.Any())
            {
                var crews = new List<Crew>
                {
                    new Crew { Movie = jiuJitsu, Person = adminPerson, Job = "Director" },
                    new Crew { Movie = tenet, Person = johnDoe, Job = "Producer" }
                };

                context.Crews.AddRange(crews);
                context.SaveChanges();
            }

            // ---------------------
            // CASTS
            // ---------------------
            if (jiuJitsu != null && matrix != null && adminPerson != null && johnDoe != null && !context.Casts.Any())
            {
                var casts = new List<Cast>
                {
                    new Cast { Movie = jiuJitsu, Person = adminPerson, Name = "Admin Person", Character = "Fighter" },
                    new Cast { Movie = matrix, Person = johnDoe, Name = "John Doe", Character = "Neo" }
                };

                context.Casts.AddRange(casts);
                context.SaveChanges();
            }
        }
    }
}