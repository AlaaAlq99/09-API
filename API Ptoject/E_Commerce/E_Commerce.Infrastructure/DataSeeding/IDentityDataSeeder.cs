

using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.DataSeeding
{
    public class IDentityDataSeeder: IDataSeeder
    {
        private readonly StoreIdentityDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        public IDentityDataSeeder(StoreIdentityDbContext dbContext, UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }



        public async Task SeedDataAsync()
        {
            // Implement your data seeding logic here
            // For example, you can create default roles and users for your application

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any()) await dbContext.Database.MigrateAsync();
            if (!await roleManager.Roles.AnyAsync())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }
            if (!await userManager.Users.AnyAsync())
            {
                var admin = new ApplicationUser
                {
                    DisplayName = "alaaa ashraf",
                    Email = "alaaa@example.com",
                    UserName = "alaaa",
                    PhoneNumber = "01534908723"


                };

              var creationResult =   await userManager.CreateAsync(admin, "Admin@123");
                if(creationResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "SuperAdmin");
                }

            }
        }

    }
}
