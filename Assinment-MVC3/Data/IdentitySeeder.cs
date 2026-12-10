using Assinment_MVC3.Models;
using Microsoft.AspNetCore.Identity;

namespace Assinment_MVC3.Data
{
    public static class IdentitySeeder
    {
        public const string SuperAdminRole = "SuperAdmin";

        public const string AdminRole = "Admin";

        // The slides name the accounts but not a password. This one matches the reset-password rule.
        private const string SeedPassword = "P@ssw0rd";

        public static async Task SeedAsync(IServiceProvider services)
        {
            var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();

            await EnsureRoleAsync(roles, SuperAdminRole);
            await EnsureRoleAsync(roles, AdminRole);

            await EnsureUserAsync(users, new ApplicationUser
            {
                UserName = "GymAdmin",
                Email = "Admin@gym.com",
                PhoneNumber = "01000000000",
                FirstName = "Gym",
                LastName = "Admin",
                EmailConfirmed = true
            }, SuperAdminRole);

            await EnsureUserAsync(users, new ApplicationUser
            {
                UserName = "FrontDesk",
                Email = "desk@gym.com",
                PhoneNumber = "01100000000",
                FirstName = "Front",
                LastName = "Desk",
                EmailConfirmed = true
            }, AdminRole);
        }

        private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roles, string name)
        {
            if (!await roles.RoleExistsAsync(name))
            {
                await roles.CreateAsync(new IdentityRole(name));
            }
        }

        private static async Task EnsureUserAsync(UserManager<ApplicationUser> users, ApplicationUser user, string role)
        {
            var existing = await users.FindByEmailAsync(user.Email!);
            if (existing is null)
            {
                var created = await users.CreateAsync(user, SeedPassword);
                if (!created.Succeeded)
                {
                    return;
                }

                existing = user;
            }

            if (!await users.IsInRoleAsync(existing, role))
            {
                await users.AddToRoleAsync(existing, role);
            }
        }
    }
}
