using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ascenso.Integration.Tests.Infrastructure;

namespace Ascenso.Integration.Tests.Foundation;

/// <summary>
/// M1: el middleware CORS va antes del de ProblemDetails y este preserva las cabeceras CORS tras Response.Clear(),
/// de modo que el navegador (http://localhost:3000) pueda leer los errores 4xx/5xx problem+json.
/// </summary>
[Collection(AscensoApiFactory.CollectionName)]
public sealed class CorsProblemDetailsTests
{
    private const string AllowedOrigin = "http://localhost:3000";
    private const string AllowOriginHeader = "Access-Control-Allow-Origin";

    private readonly AscensoApiFactory _factory;

    public CorsProblemDetailsTests(AscensoApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Error_401_Del_Challenge_JWT_Incluye_Cabecera_CORS()
    {
        var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/catalogos/semilla");
        request.Headers.Add("Origin", AllowedOrigin);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        AssertCorsHeader(response);
    }

    [Fact]
    public async Task Error_400_Del_Middleware_ProblemDetails_Incluye_Cabecera_CORS()
    {
        var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/login")
        {
            Content = JsonContent.Create(new { email = "correo-invalido", password = "" })
        };
        request.Headers.Add("Origin", AllowedOrigin);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        AssertCorsHeader(response);
    }

    [Fact]
    public async Task Error_401_Credenciales_Invalidas_Del_Middleware_Incluye_Cabecera_CORS()
    {
        var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/login")
        {
            Content = JsonContent.Create(new { email = "coord1@ascenso.org", password = "ClaveIncorrecta!" })
        };
        request.Headers.Add("Origin", AllowedOrigin);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        AssertCorsHeader(response);
    }

    [Fact]
    public async Task Error_500_Seguro_Del_Middleware_Incluye_Cabecera_CORS()
    {
        var authClient = await _factory.CreateAuthenticatedClientAsync("coord1@ascenso.org");
        var authorization = authClient.DefaultRequestHeaders.Authorization;
        Assert.NotNull(authorization);

        await using var failingFactory = InternalServerErrorHttpTests.CreateFactoryWithFailingRepository(_factory);
        var client = failingFactory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/catalogos/semilla");
        request.Headers.Authorization = new AuthenticationHeaderValue(authorization.Scheme, authorization.Parameter);
        request.Headers.Add("Origin", AllowedOrigin);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        AssertCorsHeader(response);
    }

    [Fact]
    public async Task Origen_No_Permitido_No_Recibe_Cabecera_CORS()
    {
        var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/catalogos/semilla");
        request.Headers.Add("Origin", "http://origen-no-permitido.example");

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Headers.Contains(AllowOriginHeader));
    }

    private static void AssertCorsHeader(HttpResponseMessage response)
    {
        Assert.True(
            response.Headers.TryGetValues(AllowOriginHeader, out var values),
            $"Falta la cabecera {AllowOriginHeader} en la respuesta {(int)response.StatusCode}.");
        Assert.Equal(AllowedOrigin, Assert.Single(values));
    }
}
