using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Vivu.Domain.Entities;
using Vivu.Infrastructure.Data.Seeders;

namespace Vivu.Infrastructure.Data.Seeds
{
    public class RoleSeeder : BaseSeeder
    {
        public RoleSeeder(VivuDbContext context, ILogger<RoleSeeder> logger)
        : base(context, logger) { }

        public override int Order => 1; 

        public override async Task SeedAsync()
        {
            if (await HasDataAsync<Role>())
            {
                _logger.LogInformation("Roles already exist, skipping...");
                return;
            }

            var roles = new List<Role>
        {
            new Role
            {
                Id = Guid.NewGuid(),
                RoleName = "ADMIN",
                RoleDescription = "System Administrator"
            },
            new Role
            {
                Id = Guid.NewGuid(),
                RoleName = "USER",
                RoleDescription = "Regular User"
            },
            new Role
            {
                Id = Guid.NewGuid(),
                RoleName = "MODERATOR",
                RoleDescription = "Content Moderator"
            },
            new Role
            {
                Id = Guid.NewGuid(),
                RoleName = "PREMIUM",
                RoleDescription = "Premium user"
            }
        };

            await BulkInsertAsync(roles, "Roles");
        }
    }
}
