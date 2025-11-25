using BookStore.Constants;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace BookStore.Data
{
    public class DbSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider service)
        {
            var context = service.GetRequiredService<ApplicationDbContext>();
            context.Database.EnsureCreated();

            // Seed genres
            if (!context.Genres.Any())
            {
                context.Genres.AddRange(
                    new Genre { Name = "Fiction" },
                    new Genre { Name = "Non-Fiction" },
                    new Genre { Name = "Sci-Fi" }
                );
                await context.SaveChangesAsync();
            }

            // Seed books
            if (!context.Books.Any())
            {
                var fictionGenre = context.Genres.FirstOrDefault(g => g.Name == "Fiction");
                context.Books.AddRange(
                    new Book
                    {
                        BookName = "1984",
                        AuthorName = "George Orwell",
                        GenreId = fictionGenre.Id,
                        Price = 399,
                        Image = "1.jpg"
                    },
                    new Book
                    {
                        BookName = "1988",
                        AuthorName = "James Heriot",
                        GenreId = fictionGenre.Id,
                        Price = 250,
                        Image = "2.jpg"
                    },
                    new Book
                    {
                        BookName = "Brave New World",
                        AuthorName = "Aldous Huxley",
                        GenreId = fictionGenre.Id,
                        Price = 450,
                        Image = "1.jpg"
                    }
                );
                await context.SaveChangesAsync();
            }








            //roles
            var userMgr = service.GetService<UserManager<IdentityUser>>();
            var roleMgr = service.GetService<RoleManager<IdentityRole>>();

            if (!await roleMgr.RoleExistsAsync(Roles.Admin.ToString()))
                await roleMgr.CreateAsync(new IdentityRole(Roles.Admin.ToString()));

            if (!await roleMgr.RoleExistsAsync(Roles.User.ToString()))
                await roleMgr.CreateAsync(new IdentityRole(Roles.User.ToString()));

            //Create Admin user 

            var admin = new IdentityUser
            {
                UserName = "admin@bookstore.com",
                Email = "admin@bookstore.com",
                EmailConfirmed = true
            };

            var UserinDb =  await userMgr.FindByEmailAsync(admin.Email);

            if (UserinDb is null)
            {
                await userMgr.CreateAsync(admin,"Admin@123");
                await userMgr.AddToRoleAsync(admin,Roles.Admin.ToString());
            }
        }
    }

}
