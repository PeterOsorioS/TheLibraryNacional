using Microsoft.EntityFrameworkCore;
using TheLibraryNacional.Persistence.Data;

namespace TheLibraryNacional;

public static class WebApplicationExtensionsMethod
{
    public static WebApplication ExecuteDBMigration(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var contextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();

            var context = contextFactory.CreateDbContext();

            var pendingMigrations = context.Database.GetPendingMigrations();

            context.Database.Migrate();

            var appliedMigrations = context.Database.GetAppliedMigrations(); ;
        }

        return app;
    }
}
