using DataAccess.DBContext;
using DataAccess.Migrations;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;

namespace API.Services
{
    public class ContextConfig
    {
        private static readonly string seedAdminEmail = "admin@gmail.com";

        public static async Task SeedDataAsync(ShippingProjectContext context , UserManager<TbBaseUsers> userManager , RoleManager<IdentityRole<Guid>> roleManager)
        {
            {
                await SeedUserAsync(userManager, roleManager);
            }
        }
        private  static async Task SeedUserAsync(UserManager<TbBaseUsers> userManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            if(!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>("Admin" ));
            }
            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>("User"));
            }
            var adminUser = await userManager.FindByEmailAsync(seedAdminEmail);
            if(adminUser is null)
            {
                adminUser = new TbBaseUsers
                {
                    Id = Guid.NewGuid(),
                    UserName = seedAdminEmail,
                    Email = seedAdminEmail,
                    EmailConfirmed = true,  // ✅ مهم: لتجنب مشاكل تسجيل الدخول
                    SecurityStamp = Guid.NewGuid().ToString() // ✅ يفضل إضافته
                };

                var result = await userManager.CreateAsync(adminUser , "Admin@123");
                await userManager.AddToRoleAsync(adminUser , "admin");
            }
        }
    }
}
