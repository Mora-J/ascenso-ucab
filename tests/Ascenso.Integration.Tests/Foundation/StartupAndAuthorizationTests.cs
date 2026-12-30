using Ascenso.Api.Configuration;
using Ascenso.Application.Abstractions;
using Ascenso.Application.Behaviors;
using Ascenso.Application.Catalogos;
using Ascenso.Application.Exceptions;
using Ascenso.Domain.Enums;
using Ascenso.Domain.Exceptions;
using Microsoft.Extensions.Configuration;

namespace Ascenso.Integration.Tests.Foundation;

/// <summary>
/// Pruebas de arranque fail-fast (M3) y de AuthorizationBehavior 401 vs 403 (sin BD).
/// </summary>
public sealed class StartupAndAuthorizationTests
{
    private const string ValidSecret = "0123456789_0123456789_0123456789_AB";
    private const string ValidConnection = "Host=localhost;Database=x;Username=u;Password=p";

    [Fact]
    public void Arranque_Falla_Rapido_Si_Falta_Jwt_Secret()
    {
        var config = BuildConfig(connection: ValidConnection, secret: "");

        var ex = Assert.Throws<InvalidOperationException>(
            () => StartupValidation.EnsureRequiredConfiguration(config));
        Assert.Contains("Jwt:Secret", ex.Message);
    }

    [Fact]
    public void Arranque_Falla_Rapido_Si_Jwt_Secret_Es_Corto()
    {
        var config = BuildConfig(connection: ValidConnection, secret: "muy-corto");

        Assert.Throws<InvalidOperationException>(
            () => StartupValidation.EnsureRequiredConfiguration(config));
    }

    [Fact]
    public void Arranque_Falla_Rapido_Si_Falta_Cadena_De_Conexion()
    {
        var config = BuildConfig(connection: "", secret: ValidSecret);

        var ex = Assert.Throws<InvalidOperationException>(
            () => StartupValidation.EnsureRequiredConfiguration(config));
        Assert.Contains("ConnectionStrings:Postgres", ex.Message);
    }

    [Fact]
    public void Arranque_Acepta_Configuracion_Completa()
    {
        var config = BuildConfig(connection: ValidConnection, secret: ValidSecret);

        StartupValidation.EnsureRequiredConfiguration(config);
    }

    [Fact]
    public async Task AuthorizationBehavior_Sin_Sesion_Lanza_NotAuthenticated_401_No_Forbidden_403()
    {
        var behavior = CreateBehavior(new FakeCurrentUser(isAuthenticated: false, role: null));

        await Assert.ThrowsAsync<NotAuthenticatedException>(
            () => behavior.Handle(new GetCatalogosSemillaQuery(), () => Task.FromResult(EmptyDto()), CancellationToken.None));
    }

    [Fact]
    public async Task AuthorizationBehavior_Autenticado_Sin_Rol_Valido_Lanza_Forbidden_403()
    {
        var behavior = CreateBehavior(new FakeCurrentUser(isAuthenticated: true, role: null));

        await Assert.ThrowsAsync<ForbiddenException>(
            () => behavior.Handle(new GetCatalogosSemillaQuery(), () => Task.FromResult(EmptyDto()), CancellationToken.None));
    }

    [Fact]
    public async Task AuthorizationBehavior_Autenticado_Con_Rol_Continua_El_Pipeline()
    {
        var behavior = CreateBehavior(new FakeCurrentUser(isAuthenticated: true, role: RolUsuario.Postulante));
        var expected = EmptyDto();

        var result = await behavior.Handle(
            new GetCatalogosSemillaQuery(),
            () => Task.FromResult(expected),
            CancellationToken.None);

        Assert.Same(expected, result);
    }

    private static AuthorizationBehavior<GetCatalogosSemillaQuery, CatalogosSemillaDto> CreateBehavior(ICurrentUserService user)
        => new(user);

    private static CatalogosSemillaDto EmptyDto()
        => new(null, [], [], null);

    private static IConfiguration BuildConfig(string connection, string secret)
        => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = connection,
                ["Jwt:Secret"] = secret
            })
            .Build();

    private sealed class FakeCurrentUser : ICurrentUserService
    {
        public FakeCurrentUser(bool isAuthenticated, RolUsuario? role)
        {
            IsAuthenticated = isAuthenticated;
            Role = role;
        }

        public Guid? UserId => IsAuthenticated ? Guid.NewGuid() : null;
        public RolUsuario? Role { get; }
        public string? FullName => null;
        public string? Email => null;
        public bool IsAuthenticated { get; }
    }
}
