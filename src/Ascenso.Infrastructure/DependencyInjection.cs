using Ascenso.Application.Abstractions;
using Ascenso.Application.Ports;
using Ascenso.Domain.Common;
using Ascenso.Domain.Repositories;
using Ascenso.Infrastructure.Adapters.Auth;
using Ascenso.Infrastructure.Adapters.Email;
using Ascenso.Infrastructure.Adapters.Otp;
using Ascenso.Infrastructure.Adapters.Storage;
using Ascenso.Infrastructure.Adapters.Time;
using Ascenso.Infrastructure.Persistence;
using Ascenso.Infrastructure.Persistence.Repositories;
using Ascenso.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ascenso.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("La cadena de conexión 'ConnectionStrings:Postgres' es obligatoria.");
        }

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            });
        });

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<FirebaseStorageOptions>(configuration.GetSection(FirebaseStorageOptions.SectionName));
        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPasswordHasher, AspNetPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddScoped<IUnitOfWork, EfCoreUnitOfWork>();
        services.AddScoped<ISeedCatalogRepository, SeedCatalogRepository>();
        services.AddScoped<IRegistroAuditoriaRepository, RegistroAuditoriaRepository>();
        services.AddScoped<DatabaseSeeder>();

        services.AddHttpClient<IDocumentStoragePort, FirebaseStorageAdapter>();
        services.AddScoped<IEmailNotificationPort, MailpitEmailAdapter>();
        services.AddScoped<IOtpDeliveryPort, SimulatedOtpDeliveryAdapter>();

        return services;
    }
}
