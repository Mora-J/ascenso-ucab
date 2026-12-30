using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ascenso.Api.Configuration;
using Ascenso.Application.Auth;
using Ascenso.Infrastructure.Persistence;
using Ascenso.Infrastructure.Persistence.Seeds;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Ascenso.Integration.Tests.Infrastructure;

/// <summary>
/// WebApplicationFactory aislado obligatoriamente en la base de datos dedicada ascenso_test.
/// Incluye guarda explícita antes de cualquier creación, migración o TRUNCATE para proteger desarrollo.
/// </summary>
public sealed class AscensoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string DefaultDevConnectionString =
        "Host=localhost;Port=5432;Database=ascenso;Username=ascenso;Password=ascenso_dev_2026";

    public string TestConnectionString { get; }
    public string TestDatabaseName { get; }

    public AscensoApiFactory()
    {
        DotEnvLoader.LoadFromRepositoryRoot();

        var baseConnectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Postgres")
            ?? DefaultDevConnectionString;

        var builder = new NpgsqlConnectionStringBuilder(baseConnectionString);
        var baseDb = string.IsNullOrWhiteSpace(builder.Database) ? "ascenso" : builder.Database;

        builder.Database = baseDb.EndsWith("_test", StringComparison.OrdinalIgnoreCase)
            ? baseDb
            : $"{baseDb}_test";

        AssertIsTestDatabase(builder.Database);

        TestDatabaseName = builder.Database;
        TestConnectionString = builder.ConnectionString;
    }

    public static void AssertIsTestDatabase(string? databaseName)
    {
        if (string.IsNullOrWhiteSpace(databaseName) ||
            !databaseName.EndsWith("_test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Operación destructiva bloqueada: la base de datos '{databaseName}' no termina en '_test'. " +
                "Las pruebas de integración solo pueden ejecutarse contra ascenso_test.");
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Postgres", TestConnectionString);

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = TestConnectionString
            });
        });

        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions))
                .ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(TestConnectionString, npgsql =>
                {
                    npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                });
            });
        });
    }

    public async Task InitializeAsync()
    {
        await EnsureTestDatabaseExistsAsync();

        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        AssertIsTestDatabase(dbContext.Database.GetDbConnection().Database);

        await dbContext.Database.MigrateAsync();
        await ResetDatabaseAsync();
    }

    public async Task ResetDatabaseAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var currentDbName = dbContext.Database.GetDbConnection().Database;
        AssertIsTestDatabase(currentDbName);

        await dbContext.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE carreras_elegibles, universidades_aliadas, donantes, usuarios, periodos_academicos RESTART IDENTITY CASCADE;");

        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }

    public async Task<HttpClient> CreateAuthenticatedClientAsync(
        string email,
        string password = DatabaseSeeder.DefaultSeedPassword)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { email, password });

        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.NotNull(login);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login.AccessToken);

        return client;
    }

    private async Task EnsureTestDatabaseExistsAsync()
    {
        AssertIsTestDatabase(TestDatabaseName);

        var adminBuilder = new NpgsqlConnectionStringBuilder(TestConnectionString)
        {
            Database = "postgres"
        };

        await using var connection = new NpgsqlConnection(adminBuilder.ConnectionString);
        await connection.OpenAsync();

        await using var existsCmd = new NpgsqlCommand(
            "SELECT 1 FROM pg_database WHERE datname = @name;",
            connection);
        existsCmd.Parameters.AddWithValue("name", TestDatabaseName);

        var exists = await existsCmd.ExecuteScalarAsync();
        if (exists is null)
        {
            var safeIdentifier = TestDatabaseName.Replace("\"", "\"\"");
            await using var createCmd = new NpgsqlCommand(
                $"CREATE DATABASE \"{safeIdentifier}\";",
                connection);
            await createCmd.ExecuteNonQueryAsync();
        }
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
    }
}
