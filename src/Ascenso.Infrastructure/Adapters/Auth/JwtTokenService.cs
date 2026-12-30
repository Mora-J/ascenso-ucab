using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ascenso.Application.Abstractions;
using Ascenso.Domain.Common;
using Ascenso.Domain.SeedReferences;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Ascenso.Infrastructure.Adapters.Auth;

public sealed class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly IClock _clock;

    public JwtTokenService(IOptions<JwtOptions> options, IClock clock)
    {
        _options = options.Value;
        _clock = clock;
    }

    public AuthTokenResult GenerateToken(UsuarioRef usuario)
    {
        if (string.IsNullOrWhiteSpace(_options.Secret) || _options.Secret.Length < 32)
        {
            throw new InvalidOperationException("Jwt:Secret debe configurarse con al menos 32 caracteres.");
        }

        var nowUtc = _clock.UtcNow;
        var expiresAtUtc = nowUtc.AddMinutes(_options.ExpiresMinutes > 0 ? _options.ExpiresMinutes : 480);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
            new Claim(JwtRegisteredClaimNames.Name, usuario.NombreCompleto),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Name, usuario.NombreCompleto),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
            new Claim("role", usuario.Rol.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: nowUtc.UtcDateTime,
            expires: expiresAtUtc.UtcDateTime,
            signingCredentials: credentials);

        var encoded = new JwtSecurityTokenHandler().WriteToken(token);
        return new AuthTokenResult(encoded, expiresAtUtc);
    }
}
