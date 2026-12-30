using Ascenso.Domain.Enums;

namespace Ascenso.Application.Abstractions;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    RolUsuario? Role { get; }
    string? FullName { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
}
