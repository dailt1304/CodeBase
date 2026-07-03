using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vivu.Domain.Entities;
using Vivu.Infrastructure.Data.Seeders;
using Vivu.Infrastructure.Services.Auth;

namespace Vivu.Infrastructure.Data.Seeds
{
    public class UserSeeder : BaseSeeder
    {
        public UserSeeder(VivuDbContext context, ILogger<UserSeeder> logger)
            : base(context, logger) { }

        public override int Order => 2;

        public override async Task SeedAsync()
        {
            var passwordHasher = new PasswordHasher();
            var passwordHash = passwordHasher.HashPassword("Password123");

            // Roles are seeded by RoleSeeder (Order = 1)
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "ADMIN");
            var moderatorRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "MODERATOR");

            if (adminRole == null || moderatorRole == null)
            {
                throw new InvalidOperationException("Admin or Moderator roles are not seeded yet.");
            }

            var usersToSeed = new List<User>();

            // Seed Admin if not exists
            if (!await _context.Users.AnyAsync(u => u.Email == "admin@vivu.com"))
            {
                var adminUser = User.Create(
                    email: "admin@vivu.com",
                    passwordHash: passwordHash,
                    phone: "0987654321",
                    fullName: "Vivu Admin"
                );
                adminUser.AssignRole(adminRole.Id);
                adminUser.VerifyEmail();
                usersToSeed.Add(adminUser);
            }
            else
            {
                _logger.LogInformation("User admin@vivu.com already exists, skipping...");
            }

            // Seed Moderator if not exists
            if (!await _context.Users.AnyAsync(u => u.Email == "moderator@vivu.com"))
            {
                var moderatorUser = User.Create(
                    email: "moderator@vivu.com",
                    passwordHash: passwordHash,
                    phone: "1234567890",
                    fullName: "Vivu Moderator"
                );
                moderatorUser.AssignRole(moderatorRole.Id);
                moderatorUser.VerifyEmail();
                usersToSeed.Add(moderatorUser);
            }
            else
            {
                _logger.LogInformation("User moderator@vivu.com already exists, skipping...");
            }

            if (usersToSeed.Count == 0)
            {
                _logger.LogInformation("No users to seed.");
                return;
            }

            await BulkInsertAsync(usersToSeed, "Users");
        }
    }
}