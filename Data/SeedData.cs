using Microsoft.AspNetCore.Identity;
using PolyDemo.Models;
using System.Security.Claims;

namespace PolyDemo.Data
{
    public class SeedData
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // =====TẠO ROLE =====
            string[] roles = { "Admin", "Sales" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // ===== ADMIN =====
            var admin = await userManager.FindByEmailAsync("doanvth@fpt.edu.vn");
            if (admin != null)
            {
                await AssignRoleAndClaim(
                    userManager,
                    admin,
                    "Admin",
                    new[]
                    {
                        new Claim("Admin", "true"),
                        new Claim("CreateProduct", "true")
                    });
            }

            // =====SALES =====
            var sales = await userManager.FindByEmailAsync("sales@fpt.edu.vn");
            if (sales != null)
            {
                await AssignRoleAndClaim(
                    userManager,
                    sales,
                    "Sales",
                    new[]
                    {
                        new Claim("Sales", "true"),
                        new Claim("CreateProduct", "true")
                    });
            }
        }

        private static async Task AssignRoleAndClaim(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            string role,
            Claim[] claims)
        {
            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);

            var userClaims = await userManager.GetClaimsAsync(user);
            foreach (var claim in claims)
            {
                if (!userClaims.Any(c => c.Type == claim.Type))
                    await userManager.AddClaimAsync(user, claim);
            }
        }
    }
}
