using Ascenso.Domain.SeedReferences;

namespace Ascenso.Application.Abstractions;

public sealed record AuthTokenResult(string AccessToken, DateTimeOffset ExpiresAtUtc);

public interface ITokenService
{
    AuthTokenResult GenerateToken(UsuarioRef usuario);
}
