
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata;
using MVC.Entities.Identity;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
namespace MVC.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if (!userManager.Users.Any())
            {
                var SuperAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "Admin@gym.com",
                    PhoneNumber = "0123456781",

                };

                var Admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "0123456782",

                };
                var user1 = new ApplicationUser()
                {
                    FirstName = "Esraa",
                    LastName = "Mohamed",
                    UserName = "EsraaMohamed",
                    Email = "esra2.mohamed2006@gmail.com",
                    PhoneNumber = "0123456783",

                };

                var user2 = new ApplicationUser()
                {
                    FirstName = "Doha",
                    LastName = "Mohamed",
                    UserName = "DohaMohamed",
                    Email = "dohamohamed8344@gmail.com",
                    PhoneNumber = "0123456784",

                };

                var result = await userManager.CreateAsync(SuperAdmin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");
                }

                result = await userManager.CreateAsync(Admin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(Admin, "Admin");
                }

                result = await userManager.CreateAsync(user1, "User@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user1, "Admin");
                }

                result = await userManager.CreateAsync(user2, "User@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user2, "Admin");
                }

                logger.LogInformation("Identity data seeding completed successfully.");
            }
        }
    }
    
}
