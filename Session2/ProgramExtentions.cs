using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.DataSeeding;
using MVC.Entities.Identity;
using Microsoft.AspNetCore.Identity;    


namespace MVC
{
    public static class ProgramExtentions
    {
        public static async Task  MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingMigrations = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} pending migrations");
                await dbcontext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath,"wwwroot","Files");
            await GymDataSeeding.SeedAsync(dbcontext,seedPath, logger);

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            await IdentityDataSeeding.SeedIdentityAsync(roleManager,userManager, logger);
        }
    }
}
