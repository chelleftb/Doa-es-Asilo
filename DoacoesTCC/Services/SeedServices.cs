using DoacoesTCC.Data;
using DoacoesTCC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace DoacoesTCC.Services
{
    public class SeedServices
    {
        public static async Task SeedDataBase(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DoacoesContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedServices>>();

            try
            {
                logger.LogInformation("Ensuring the database is created.");
                await context.Database.EnsureCreatedAsync();

                // Seed roles
                logger.LogInformation("Seeding roles: Admin, User");
                await AddRoleAsync(roleManager, "Admin", logger);
                await AddRoleAsync(roleManager, "User", logger);

                // Seed admin user
                logger.LogInformation("Seeding admin user.");
                await SeedAdminUserAsync(userManager, logger);

                // Seed default user (optional)
                logger.LogInformation("Seeding default user.");
                await SeedDefaultUserAsync(userManager, logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
                throw; // opcional: re-lança para falhar startup se crítico
            }
        }

        private static async Task AddRoleAsync(RoleManager<IdentityRole> roleManager, string roleName, ILogger logger)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var role = new IdentityRole(roleName);
                var result = await roleManager.CreateAsync(role);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    logger.LogError("Failed to create role '{RoleName}': {Errors}", roleName, errors);
                    throw new InvalidOperationException($"Failed to create role '{roleName}': {errors}");
                }

                logger.LogInformation("Role '{RoleName}' created successfully.", roleName);
            }
            else
            {
                logger.LogInformation("Role '{RoleName}' already exists.", roleName);
            }
        }

        private static async Task SeedAdminUserAsync(UserManager<User> userManager, ILogger logger)
        {
            var adminEmail = "admin@fulano.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new User
                {
                    FullName = "Administrador",
                    UserName = adminEmail,
                    NormalizedUserName = adminEmail.ToUpperInvariant(),
                    Email = adminEmail,
                    NormalizedEmail = adminEmail.ToUpperInvariant(),
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");

                if (result.Succeeded)
                {
                    var addToRoleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                    if (addToRoleResult.Succeeded)
                    {
                        logger.LogInformation("Admin user created and assigned to 'Admin' role.");
                    }
                    else
                    {
                        var errors = string.Join("; ", addToRoleResult.Errors.Select(e => e.Description));
                        logger.LogError("Failed to assign 'Admin' role to admin user: {Errors}", errors);
                    }
                }
                else
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    logger.LogError("Failed to create admin user: {Errors}", errors);
                    throw new InvalidOperationException($"Failed to create admin user: {errors}");
                }
            }
            else
            {
                logger.LogInformation("Admin user already exists.");
            }
        }

        private static async Task SeedDefaultUserAsync(UserManager<User> userManager, ILogger logger)
        {
            var userEmail = "user@fulano.com";
            var existingUser = await userManager.FindByEmailAsync(userEmail);

            if (existingUser == null)
            {
                var user = new User
                {
                    FullName = "Usuário Comum",
                    UserName = userEmail,
                    NormalizedUserName = userEmail.ToUpperInvariant(),
                    Email = userEmail,
                    NormalizedEmail = userEmail.ToUpperInvariant(),
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                var result = await userManager.CreateAsync(user, "User@123");

                if (result.Succeeded)
                {
                    var addToRoleResult = await userManager.AddToRoleAsync(user, "User");
                    if (addToRoleResult.Succeeded)
                    {
                        logger.LogInformation("Default user created and assigned to 'User' role.");
                    }
                    else
                    {
                        var errors = string.Join("; ", addToRoleResult.Errors.Select(e => e.Description));
                        logger.LogError("Failed to assign 'User' role to default user: {Errors}", errors);
                    }
                }
                else
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    logger.LogWarning("Failed to create default user (non-critical): {Errors}", errors);
                }
            }
            else
            {
                logger.LogInformation("Default user already exists.");
            }
        }
    }
}