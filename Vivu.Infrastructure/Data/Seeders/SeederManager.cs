using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Vivu.Infrastructure.Data.Seeders
{
    public class SeederManager
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SeederManager> _logger;

        public SeederManager(IServiceProvider serviceProvider, ILogger<SeederManager> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task SeedAllAsync()
        {
            _logger.LogInformation("Starting database seeding...");

            var seederTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(s => s.GetTypes())
                .Where(p => typeof(ISeeder).IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract)
                .ToList();

            _logger.LogInformation($"Found {seederTypes.Count} seeders");

            var seeders = seederTypes
                .Select(type => (ISeeder)ActivatorUtilities.CreateInstance(_serviceProvider, type))
                .OrderBy(s => s.Order)
                .ToList();

            foreach (var seeder in seeders)
            {
                _logger.LogInformation($"Running {seeder.GetType().Name} (Order: {seeder.Order})");

                try
                {
                    await seeder.SeedAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to run {seeder.GetType().Name}");
                    throw; 
                }
            }

            _logger.LogInformation("Database seeding completed!");
        }
    }
}
