using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vivu.Infrastructure.Data.Seeders
{
    public abstract class BaseSeeder : ISeeder
    {
        protected readonly VivuDbContext _context;
        protected readonly ILogger _logger;

        protected BaseSeeder(VivuDbContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public abstract Task SeedAsync();
        public abstract int Order { get; }

        protected async Task<bool> HasDataAsync<T>() where T : class
        {
            return await _context.Set<T>().AnyAsync();
        }

        protected async Task BulkInsertAsync<T>(List<T> entities, string entityName) where T : class
        {
            try
            {
                await _context.Set<T>().AddRangeAsync(entities);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Seeded {entities.Count} {entityName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to seed {entityName}");
                throw;
            }
        }
    }
}
