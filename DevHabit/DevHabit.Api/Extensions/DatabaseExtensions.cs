using DevHabit.Api.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevHabit.Api.Extensions;

public static class DatabaseExtensions
 {
   public static async Task ApplyMigrationsAsync(this WebApplication app)
   {
        ArgumentNullException.ThrowIfNull(app);
        using IServiceScope scope = app.Services.CreateScope();
        await using ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            await dbContext.Database.MigrateAsync();
            app.Logger.LogInformation("Database migrations applied successfully");
        }
        catch (Exception e)
        {
            app.Logger.LogError(e, "An error occurred while applying database migration");
            throw new InvalidOperationException(
        "Failed to apply database migrations during application startup.",
            e);
        }
   }
}

