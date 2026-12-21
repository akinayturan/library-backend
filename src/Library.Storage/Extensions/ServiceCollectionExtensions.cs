using EntityFrameworkCore.Projectables.Infrastructure;
using Laraue.EfCoreTriggers.PostgreSql.Extensions;
using Library.Storage.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Library.Storage.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStorage(this IServiceCollection that, string connectionString)
    {
        var psql = new NpgsqlDataSourceBuilder(connectionString)
            .EnableDynamicJson()
            .Build();

        return that
            .AddSingleton(psql)
            .AddScoped<FileService>()
            .AddScoped<LanguageService>()
            .AddDbContext<AppDbContext>(
                options => options
                    .ConfigureWarnings(a => a.Ignore(RelationalEventId.OptionalDependentWithAllNullPropertiesWarning))
                    .UseNpgsql(psql,
                        psql => psql.SetPostgresVersion(17, 1)
                            .MigrationsAssembly("Library.Storage")
                            .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
                    )
                    .UsePostgreSqlTriggers()
                    .UseProjectables(a => a.CompatibilityMode(CompatibilityMode.Full)));
    }
}