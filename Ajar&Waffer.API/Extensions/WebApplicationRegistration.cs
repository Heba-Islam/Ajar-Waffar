using Ajar_Waffer.Persistence.Data.DbContexts;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Extensions
{
    public static class WebApplicationRegistration
    {
        public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<Ajar_WafferDbContext>();
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            return app;
        }
        public static async Task<WebApplication> SeedDataAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var DataInitiaizerService = scope.ServiceProvider.GetRequiredService<IDataIntializer>();
            await DataInitiaizerService.InitializeAsync();
            return app;
        }
    }
}
