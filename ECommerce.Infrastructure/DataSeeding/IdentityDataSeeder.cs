using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Domain.Entities.Contracts;
using ECommerce.Infrastructure.data;
using ECommerce.Infrastructure.data.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.DataSeeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataSeeder> _logger;
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<IdentityDataSeeder> logger)
        {
            _roleManager = roleManager;
            _logger = logger;
            _dbContext = dbContext;
            _userManager = userManager;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMagrations = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMagrations.Any())
                {
                    _logger.LogInformation("Applying pending migrations for Identity database...");
                    await _dbContext.Database.MigrateAsync(ct);
                    _logger.LogInformation("Pending migrations applied successfully.");
                }
                else
                {
                    _logger.LogInformation("No pending migrations found for Identity database.");
                }

                if (!await _roleManager.RoleExistsAsync("Admin"))
                {
                    var adminRole = new IdentityRole("Admin");
                    var superAdminRole = new IdentityRole("SuperAdmin");
                    await _roleManager.CreateAsync(adminRole);
                    _logger.LogInformation("Admin role created.");
                    await _roleManager.CreateAsync(superAdminRole);
                    _logger.LogInformation("SuperAdmin role created.");
                }

                if (!await _userManager.Users.AnyAsync())
                {
                    var adminUser = new ApplicationUser
                    {
                        DisplayName = "Nada Soliman",
                        UserName = "nadasoliman",
                        PhoneNumber = "01125519191",
                        Email = "nadasoliman@example.com",
                        FirstName = "Nada",
                        LastName = "Soliman"
                    };
                    var creationResult = await _userManager.CreateAsync(adminUser, "P@ssw0rd");
                    if (creationResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                    }
                    else
                    {
                        _logger.LogError("Failed to create admin user: {Errors}", string.Join(", ", creationResult.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to seed Identity database.");
                throw;
            }
        }
    }
}