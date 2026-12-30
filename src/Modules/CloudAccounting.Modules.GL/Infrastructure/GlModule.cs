using CloudAccounting.Common.Presentation.Endpoints;
using CloudAccounting.Modules.GL.Application.Data;
using CloudAccounting.Modules.GL.Domain.Tenants;
using CloudAccounting.Modules.GL.Infrastructure.Database;
using CloudAccounting.Common.Infrastructure.Interceptors;
using CloudAccounting.Modules.GL.Infrastructure.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CloudAccounting.Common.Infrastructure.Outbox;

namespace CloudAccounting.Modules.GL.Infrastructure;

public static class GlModule
{
    public static IServiceCollection AddGlModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddEndpoints(typeof(GlModule).Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GlDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.GL))
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(sp.GetRequiredService<PublishDomainEventsInterceptor>()));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<GlDbContext>());
        services.AddScoped<ITenantRepository, TenantRepository>();
    }
}
