using MiBlazorMudApp.AccessData.Data;
using MiBlazorMudApp.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiBlazorMudApp.Backend.Data
{
    public class SeedDb
    {
        private readonly DataContext _context;
        private readonly ILogger<SeedDb> _logger;

        public SeedDb(DataContext context, ILogger<SeedDb> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                var pending = await _context.Database.GetPendingMigrationsAsync();

                if (pending.Any())
                {
                    _logger.LogInformation("Applying {Count} pending migrations...", pending.Count());
                    await _context.Database.MigrateAsync();
                }
                else
                {
                    _logger.LogInformation("No pending migrations.");
                }

                await CheckCountriesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while migrating the database.");
                throw;
            }
        }

        private async Task CheckCountriesAsync()
        {
            if (!_context.Countries.Any())
            {
                _context.Countries.Add(new Country
                {
                    Name = "Colombia",
                    Code = "COL",
                    States = new List<State>
                    {
                        new State
                        {
                            Name = "Antioquia",
                            Cities = new List<City>
                            {
                                new City { Name = "Medellin" },
                                new City { Name = "Envigado" },
                                new City { Name = "Bello" },
                                new City { Name = "Itagui" },
                                new City { Name = "Rionegro" }
                            }
                        },
                        new State { Name = "Cundinamarca" },
                        new State { Name = "Santander" },
                        new State
                        {
                            Name = "Cordoba",
                            Cities = new List<City>
                            {
                                new City { Name = "Monteria" },
                                new City { Name = "Cereté" },
                                new City { Name = "Planeta Rica" },
                                new City { Name = "Montelíbano" },
                                new City { Name = "Lorica" }
                            }
                        },
                        new State { Name = "Valle del Cauca" },
                        new State { Name = "Bolivar" },
                        new State
                        {
                            Name = "Atlantico",
                            Cities = new List<City>
                            {
                                new City { Name = "Barranquilla" },
                                new City { Name = "Soledad" },
                                new City { Name = "Malambo" },
                                new City { Name = "Galapa" },
                                new City { Name = "Puerto Colombia" }
                            }
                        },
                        new State { Name = "Risaralda" },
                        new State { Name = "Boyaca" },
                        new State { Name = "Tolima" }
                    }
                });

                await _context.SaveChangesAsync();
            }
        }
    }
}