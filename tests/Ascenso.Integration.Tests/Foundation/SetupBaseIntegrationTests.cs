using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ascenso.Api.Middleware;
using Ascenso.Application.Auth;
using Ascenso.Application.Catalogos;
using Ascenso.Application.Exceptions;
using Ascenso.Domain.Common;
using Ascenso.Domain.Exceptions;
using Ascenso.Infrastructure.Persistence;
using Ascenso.Infrastructure.Persistence.Seeds;
using Ascenso.Integration.Tests.Infrastructure;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace Ascenso.Integration.Tests.Foundation;

[Collection(AscensoApiFactory.CollectionName)]
public sealed class SetupBaseIntegrationTests
{
    private readonly AscensoApiFactory _factory;

    public SetupBaseIntegrationTests(AscensoApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Aislamiento_En_AscensoTest_Guarda_Migraciones_Indice_Y_Seeds_Idempotentes()
    {
        // 1. La guarda debe rechazar explícitamente bases de datos que no terminen en _test
        Assert.Throws<InvalidOperationException>(() => AscensoApiFactory.AssertIsTestDatabase("ascenso"));
        Assert.Throws<InvalidOperationException>(() => AscensoApiFactory.AssertIsTestDatabase("production"));
        Assert.EndsWith("_test", _factory.TestDatabaseName, StringComparison.OrdinalIgnoreCase);

        // 1b. La guarda también debe rechazar hosts que no sean locales
        Assert.Throws<InvalidOperationException>(() => AscensoApiFactory.AssertIsLocalHost("db.produccion.example.com"));
        Assert.Throws<InvalidOperationException>(() => AscensoApiFactory.AssertIsLocalHost("localhost,db.remota.example.com"));
        AscensoApiFactory.AssertIsLocalHost("localhost");
        AscensoApiFactory.AssertIsLocalHost("127.0.0.1");

        await using var scope = _factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(_factory.TestDatabaseName, dbContext.Database.GetDbConnection().Database);

        // 1c. El TRUNCATE se genera desde el modelo de EF Core: cubre todas las tablas y excluye el historial de migraciones
        var truncateSql = AscensoApiFactory.BuildTruncateSql(dbContext.Model);
        foreach (var table in new[] { "carreras_elegibles", "donantes", "periodos_academicos", "universidades_aliadas", "usuarios" })
        {
            Assert.Contains($"\"{table}\"", truncateSql);
        }
        Assert.DoesNotContain("__EFMigrationsHistory", truncateSql);

        // 2. Ejecutar el seeder nuevamente debe ser 100 % idempotente
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();

        Assert.Equal(1, await dbContext.PeriodosAcademicos.CountAsync());
        Assert.Equal(3, await dbContext.Donantes.CountAsync());
        Assert.Equal(3, await dbContext.UniversidadesAliadas.CountAsync());
        Assert.Equal(4, await dbContext.CarrerasElegibles.CountAsync());
        Assert.Equal(11, await dbContext.Usuarios.CountAsync());

        // 3. Verificar existencia real del índice funcional insensible a mayúsculas en PostgreSQL
        await using var conn = new NpgsqlConnection(_factory.TestConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM pg_indexes WHERE tablename = 'usuarios' AND indexname = 'ux_usuarios_correo_lower';",
            conn);
        var indexCount = Convert.ToInt64(await cmd.ExecuteScalarAsync());
        Assert.Equal(1L, indexCount);
    }

    [Fact]
    public async Task Health_Endpoint_Debe_Retornar_200_Y_Estado_Conectado()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("ok", doc.RootElement.GetProperty("status").GetString());
        Assert.Equal("connected", doc.RootElement.GetProperty("database").GetString());
        Assert.True(doc.RootElement.TryGetProperty("timestampUtc", out _));
        Assert.True(doc.RootElement.TryGetProperty("timestampCaracas", out _));
    }

    [Fact]
    public async Task Auth_Login_Y_Catalogos_Semilla_Respetan_JWT_Y_Roles_Base_CP_I_08()
    {
        var anonymousClient = _factory.CreateClient();

        // Sin token -> 401 ProblemDetails
        var unauthResponse = await anonymousClient.GetAsync("/api/v1/catalogos/semilla");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthResponse.StatusCode);
        Assert.Equal("application/problem+json", unauthResponse.Content.Headers.ContentType?.MediaType);

        // Credenciales inválidas -> 401 ProblemDetails
        var badLoginResponse = await anonymousClient.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { email = "coord1@ascenso.org", password = "ClaveIncorrecta!" });
        Assert.Equal(HttpStatusCode.Unauthorized, badLoginResponse.StatusCode);
        Assert.Equal("application/problem+json", badLoginResponse.Content.Headers.ContentType?.MediaType);
        using (var badDoc = JsonDocument.Parse(await badLoginResponse.Content.ReadAsStringAsync()))
        {
            Assert.Equal(ErrorCodes.CredencialesInvalidas, badDoc.RootElement.GetProperty("code").GetString());
        }

        // Validación de entrada -> 400 ValidationProblemDetails
        var invalidFormatResponse = await anonymousClient.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { email = "correo-invalido", password = "" });
        Assert.Equal(HttpStatusCode.BadRequest, invalidFormatResponse.StatusCode);
        Assert.Equal("application/problem+json", invalidFormatResponse.Content.Headers.ContentType?.MediaType);
        using (var invalidDoc = JsonDocument.Parse(await invalidFormatResponse.Content.ReadAsStringAsync()))
        {
            Assert.Equal(ErrorCodes.ValidacionEntrada, invalidDoc.RootElement.GetProperty("code").GetString());
            Assert.True(invalidDoc.RootElement.GetProperty("errors").TryGetProperty("email", out _));
            Assert.True(invalidDoc.RootElement.GetProperty("errors").TryGetProperty("password", out _));
        }

        // Postulante autenticado -> obtiene catálogos sin lista de evaluadores
        var postulanteClient = await _factory.CreateAuthenticatedClientAsync("postulante1@correo.com");
        var postulanteCatalogos = await postulanteClient.GetFromJsonAsync<CatalogosSemillaDto>("/api/v1/catalogos/semilla");
        Assert.NotNull(postulanteCatalogos);
        Assert.Equal("2026-2", postulanteCatalogos.PeriodoActual?.Codigo);
        Assert.Equal(3, postulanteCatalogos.Donantes.Count);
        Assert.Equal(3, postulanteCatalogos.Universidades.Count);
        Assert.Null(postulanteCatalogos.Evaluadores);

        // Coordinador autenticado -> obtiene catálogos incluyendo los 3 evaluadores semilla (RF-37)
        var coordinadorClient = await _factory.CreateAuthenticatedClientAsync("coord1@ascenso.org");
        var coordCatalogos = await coordinadorClient.GetFromJsonAsync<CatalogosSemillaDto>("/api/v1/catalogos/semilla");
        Assert.NotNull(coordCatalogos);
        Assert.NotNull(coordCatalogos.Evaluadores);
        Assert.Equal(3, coordCatalogos.Evaluadores.Count);

        // /api/v1/auth/me retorna perfil autenticado
        var me = await coordinadorClient.GetFromJsonAsync<AuthUserDto>("/api/v1/auth/me");
        Assert.NotNull(me);
        Assert.Equal("coord1@ascenso.org", me.Email);
        Assert.Equal("CoordinadorDePrograma", me.Role);
    }

    [Fact]
    public async Task Middleware_No_Enmascara_ArgumentException_Generica_Como_400_Y_Responde_500_Seguro()
    {
        // Un ArgumentException genérico es un defecto del servidor: 500 genérico, sin exponer su mensaje.
        var (statusCode, contentType, body) = await InvokeMiddlewareAsync(
            new ArgumentException("detalle interno sensible: columna presupuesto_total"));

        Assert.Equal(StatusCodes.Status500InternalServerError, statusCode);
        Assert.StartsWith("application/problem+json", contentType);
        Assert.Contains(ErrorCodes.ErrorInterno, body);
        Assert.DoesNotContain("presupuesto_total", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ProblemDetails_Middleware_Separa_Codigos_400_401_403_404_409_Y_422()
    {
        // 400 ValidationException
        var (s400, ct400, b400) = await InvokeMiddlewareAsync(
            new ValidationException([new ValidationFailure("PresupuestoTotal", "El monto excede el tope.")]));
        Assert.Equal(400, s400);
        Assert.StartsWith("application/problem+json", ct400);
        Assert.Contains("\"presupuestoTotal\"", b400);

        // 401 InvalidCredentialsException
        var (s401, _, b401) = await InvokeMiddlewareAsync(new InvalidCredentialsException());
        Assert.Equal(401, s401);
        Assert.Contains(ErrorCodes.CredencialesInvalidas, b401);

        // 401 NotAuthenticatedException (sin sesión)
        var (s401NoSession, _, _) = await InvokeMiddlewareAsync(new NotAuthenticatedException());
        Assert.Equal(401, s401NoSession);

        // 403 ForbiddenException
        var (s403, _, b403) = await InvokeMiddlewareAsync(new ForbiddenException("Sin permiso."));
        Assert.Equal(403, s403);
        Assert.Contains(ErrorCodes.AccesoDenegado, b403);

        // 404 NotFoundException
        var (s404, _, b404) = await InvokeMiddlewareAsync(new NotFoundException("No encontrado."));
        Assert.Equal(404, s404);
        Assert.Contains(ErrorCodes.RecursoNoEncontrado, b404);

        // 409 DbUpdateConcurrencyException (xmin)
        var (s409Conc, _, b409Conc) = await InvokeMiddlewareAsync(new DbUpdateConcurrencyException("xmin mismatch"));
        Assert.Equal(409, s409Conc);
        Assert.Contains(ErrorCodes.ConcurrenciaConflicto, b409Conc);

        // 409 DbUpdateException con PostgresException 23505
        var pg23505 = new PostgresException("duplicate key", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation);
        var (s409Dup, _, b409Dup) = await InvokeMiddlewareAsync(new DbUpdateException("unique violation", pg23505));
        Assert.Equal(409, s409Dup);
        Assert.Contains(ErrorCodes.RegistroDuplicado, b409Dup);

        // 422 DomainRuleViolationException
        var (s422, _, b422) = await InvokeMiddlewareAsync(
            new DomainRuleViolationException("PRESUPUESTO_INSUFICIENTE", "Saldo insuficiente."));
        Assert.Equal(422, s422);
        Assert.Contains("PRESUPUESTO_INSUFICIENTE", b422);
    }

    private static async Task<(int StatusCode, string ContentType, string Body)> InvokeMiddlewareAsync(Exception exceptionToThrow)
    {
        var context = new DefaultHttpContext
        {
            TraceIdentifier = "test-trace-id"
        };
        context.Request.Path = "/api/v1/test-probe";
        context.Response.Body = new MemoryStream();

        var middleware = new ProblemDetailsExceptionMiddleware(
            _ => throw exceptionToThrow,
            NullLogger<ProblemDetailsExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(context.Response.Body);
        var body = await reader.ReadToEndAsync();

        return (context.Response.StatusCode, context.Response.ContentType ?? string.Empty, body);
    }
}
