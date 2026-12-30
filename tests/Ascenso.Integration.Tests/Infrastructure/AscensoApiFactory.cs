using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ascenso.Api.Configuration;
using Ascenso.Application.Auth;
using Ascenso.Infrastructure.Persistence;
using Ascenso.Infrastructure.Persistence.Seeds;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Ascenso.Integration.Tests.Infrastructure;

/// <summary>
/// WebApplicationFactory aislado obligatoriamente en la base de datos dedicada ascenso_test.
/// Incluye guarda explícita (sufijo _test y host local) antes de cualquier creación, migración o TRUNCATE
/// para proteger los datos de desarrollo. Se comparte entre clases mediante ICollectionFixture
/// (colección "Integration"), por lo que las clases de prueba nunca ejecutan TRUNCATE en paralelo.
/// </summary>
public sealed class AscensoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string CollectionName = "Integration";

    /// <summary>Secreto JWT exclusivo de pruebas (no es un secreto real; Program.cs exige 32+ caracteres).</summary>
    private const string TestJwtSecret = "Ascenso_Tests_Only_JwtSigningKey_0123456789_ABCDEF";

    private static readonly string[] AllowedLocalHosts = ["localhost", "127.0.0.1", "::1"];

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
        AssertIsLocalHost(builder.Host);

        TestDatabaseName = builder.Database;
        TestConnectionString = builder.ConnectionString;

        // Program.cs lee la configuración de forma temprana (fail-fast); las variables de entorno son la
        // única vía que ve ese código antes de que WebApplicationFactory aplique sus overrides.
        Environment.SetEnvironmentVariable("ConnectionStrings__Postgres", TestConnectionString);
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("Jwt__Secret")))
        {
            Environment.SetEnvironmentVariable("Jwt__Secret", TestJwtSecret);
        }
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

    /// <summary>Bloquea cualquier host que no sea local (acepta una lista separada por comas de Npgsql).</summary>
    public static void AssertIsLocalHost(string? host)
    {
        var hosts = (host ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (hosts.Length == 0 ||
            hosts.Any(h => !AllowedLocalHosts.Contains(h, StringComparer.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Operación destructiva bloqueada: el host '{host}' no es local (localhost/127.0.0.1). " +
                "Las pruebas de integración solo pueden ejecutarse contra una instancia local.");
        }
    }

    /// <summary>
    /// Genera el TRUNCATE a partir del modelo de EF Core (todas las tablas mapeadas), excluyendo __EFMigrationsHistory.
    /// </summary>
    public static string BuildTruncateSql(IModel model)
    {
        var tables = model.GetEntityTypes()
            .Select(e => (Schema: e.GetSchema(), Table: e.GetTableName()))
            .Where(t => !string.IsNullOrWhiteSpace(t.Table) &&
                        !string.Equals(t.Table, "__EFMigrationsHistory", StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .Select(t => string.IsNullOrWhiteSpace(t.Schema)
                ? QuoteIdentifier(t.Table!)
                : $"{QuoteIdentifier(t.Schema)}.{QuoteIdentifier(t.Table!)}")
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();

        if (tables.Count == 0)
        {
            throw new InvalidOperationException("El modelo de EF Core no expone tablas para truncar.");
        }

        return $"TRUNCATE TABLE {string.Join(", ", tables)} RESTART IDENTITY CASCADE;";
    }

    private static string QuoteIdentifier(string identifier)
        => "\"" + identifier.Replace("\"", "\"\"") + "\"";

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
        AssertIsLocalHost(new NpgsqlConnectionStringBuilder(dbContext.Database.GetConnectionString()).Host);

        await dbContext.Database.MigrateAsync();
        await ResetDatabaseAsync();
    }

    public async Task ResetDatabaseAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var effective = new NpgsqlConnectionStringBuilder(dbContext.Database.GetConnectionString());
        AssertIsTestDatabase(effective.Database);
        AssertIsTestDatabase(dbContext.Database.GetDbConnection().Database);
        AssertIsLocalHost(effective.Host);

        var truncateSql = BuildTruncateSql(dbContext.Model);
        await dbContext.Database.ExecuteSqlRawAsync(truncateSql);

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
        AssertIsLocalHost(new NpgsqlConnectionStringBuilder(TestConnectionString).Host);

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
