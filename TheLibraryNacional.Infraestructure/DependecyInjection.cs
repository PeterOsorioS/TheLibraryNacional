using CoreAdelaida.Domain.Common.Options.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using TheLibraryNacional.Persistence.Data;
using TheLibraryNacional.Service.UnitOfWork;
using TheLibraryNacional.Persistence.UnitOfWorkS;

namespace TheLibraryNacional.Persistence;

public static class DependecyInjection
{
    private static IServiceCollection AddEFCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.ConfigureOptions<DatabaseOptionsSetup>();

        services.AddDbContextFactory<AppDbContext>(
            (serviceProvider, dbContextOptionsBuilder) =>
            {
                var databaseOptions = serviceProvider.GetService<IOptions<DatabaseOptions>>()!.Value;

                dbContextOptionsBuilder.UseSqlServer(databaseOptions.ConnectionString, sqlServerOptionsAction =>
                {
                    sqlServerOptionsAction.EnableRetryOnFailure(databaseOptions.MaxRetryCount);
                    sqlServerOptionsAction.CommandTimeout(databaseOptions.CommandTimeout);
                    sqlServerOptionsAction.MigrationsAssembly(typeof(DependecyInjection).Assembly.FullName);
                });
                dbContextOptionsBuilder.EnableDetailedErrors(databaseOptions.EnableDetailedErrors);
                dbContextOptionsBuilder.EnableSensitiveDataLogging(databaseOptions.EnableSensitiveDataLogging);
            });

        return services;
    }
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {    
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        //EF Core
        services.AddEFCore(configuration);

        //Repositories
        services.AddRepositories();

        return services;
    }

}
