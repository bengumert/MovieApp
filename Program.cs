using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp.Web.DependencyInjection;
using MovieAppWeb.Data;

namespace MovieAppWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Connection string (appsettings.json veya default)
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                                   ?? "Server=.\\SQLExpress;Database=MovieAppDb;Trusted_Connection=True;MultipleActiveResultSets=true";

            // DbContext servisi
            builder.Services.AddDbContext<MovieContext>(options =>
                options.UseSqlServer(connectionString));

            // MVC + Controller desteği
            builder.Services.AddControllersWithViews();

            // Repository DI
            builder.Services.AddScoped(typeof(MovieAppWeb.Data.IRepository<>), typeof(MovieAppWeb.Data.EfRepository<>));

            // ImageSharp
            builder.Services.AddImageSharp();

            var app = builder.Build();

            // Seed metodunu her ortamda �al��t�r
            DataSeeding.Seed(app);

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Movies}/{action=Index}/{id?}"
            );


            app.Run();
        }
    }
}
