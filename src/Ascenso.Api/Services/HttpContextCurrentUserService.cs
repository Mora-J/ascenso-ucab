using System.Security.Claims;
using Ascenso.Application.Abstractions;
using Ascenso.Domain.Enums;

namespace Ascenso.Api.Services;

public sealed class HttpContextCurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextCurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId
    {
        get
        {
            var raw = Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? Principal?.FindFirstValue("sub");
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public RolUsuario? Role
    {
        get
        {
            var raw = Principal?.FindFirstValue(ClaimTypes.Role)
                ?? Principal?.FindFirstValue("role");
            return Enum.TryParse<RolUsuario>(raw, ignoreCase: true, out var role) ? role : null;
        }
    }

    public string? FullName => Principal?.FindFirstValue(ClaimTypes.Name)
        ?? Principal?.FindFirstValue("name");

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email)
        ?? Principal?.FindFirstValue("email");
}
