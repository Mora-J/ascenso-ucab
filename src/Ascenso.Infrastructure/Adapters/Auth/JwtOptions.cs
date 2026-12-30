namespace Ascenso.Infrastructure.Adapters.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Ascenso.Api";
    public string Audience { get; set; } = "Ascenso.Web";
    public int ExpiresMinutes { get; set; } = 480;
}
