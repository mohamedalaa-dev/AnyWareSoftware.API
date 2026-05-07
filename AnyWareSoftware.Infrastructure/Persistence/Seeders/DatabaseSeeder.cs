using AnyWareSoftware.Application.Common;
using AnyWareSoftware.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnyWareSoftware.Infrastructure.Persistence.Seeders
{
    public class DatabaseSeeder
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(AppDbContext context, IPasswordHasher passwordHasher, ILogger<DatabaseSeeder> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            await _context.Database.MigrateAsync();

            if (!await _context.Users.AnyAsync(u => u.Role == UserRole.Admin))
            {
                _logger.LogInformation("Seeding admin user...");

                var admin = User.Create(
                    "Admin",
                    "admin@example.com",
                    _passwordHasher.Hash("Admin@123"),
                    UserRole.Admin
                );

                await _context.Users.AddAsync(admin);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Admin user seeded successfully.");
            }
        }
    }
}
