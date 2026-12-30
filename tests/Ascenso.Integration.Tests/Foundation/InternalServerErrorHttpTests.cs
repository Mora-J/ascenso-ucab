using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Ascenso.Domain.Common;
using Ascenso.Domain.Repositories;
using Ascenso.Integration.Tests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Ascenso.Integration.Tests.Foundation;

/// <summary>
/// CP-I-07: el 500 seguro se verifica con peticiones HTTP reales contra el host de pruebas,
/// forzando una excepción no controlada en infraestructura (no invocando el middleware a mano).
/// </summary>
[Collection(AscensoApiFactory.CollectionName)]
public sealed class InternalServerErrorHttpTests
{
    private readonly AscensoApiFactory _factory;

    public InternalServerErrorHttpTests(AscensoApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CP_I_07_Excepcion_No_Controlada_Por_HTTP_Real_Retorna_500_Generico_Sin_Fuga_SQL_Ni_StackTrace()
    {
        // Token real emitido por el host normal (misma configuración JWT que el host derivado).
        var authClient = await _factory.CreateAuthenticatedClientAsync("coord1@ascenso.org");
        var authorization = authClient.DefaultRequestHeaders.Authorization;
        Assert.NotNull(authorization);

        await using var failingFactory = CreateFactoryWithFailingRepository(_factory);
        var client = failingFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            authorization.Scheme,
            authorization.Parameter);

        var response = await client.GetAsync("/api/v1/catalogos/semilla");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        using var doc = JsonDocument.Parse(body);
        Assert.Equal(500, doc.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(ErrorCodes.ErrorInterno, doc.RootElement.GetProperty("code").GetString());
        Assert.Equal(
            "Ocurrió un error inesperado al procesar la solicitud.",
            doc.RootElement.GetProperty("detail").GetString());

        Assert.DoesNotContain("28P01", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("password authentication", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("periodos_academicos", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Npgsql", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("StackTrace", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("   at ", body, StringComparison.Ordinal);
        Assert.DoesNotContain("Ascenso.Application", body, StringComparison.Ordinal);
    }

    public static WebApplicationFactory<Program> CreateFactoryWithFailingRepository(AscensoApiFactory factory)
        => factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                var existing = services
                    .Where(d => d.ServiceType == typeof(ISeedCatalogRepository))
                    .ToList();
                foreach (var descriptor in existing)
                {
                    services.Remove(descriptor);
                }

                services.AddScoped<ISeedCatalogRepository, ThrowingSeedCatalogRepository>();
            }));
}
