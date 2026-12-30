using Ascenso.Domain.Enums;

namespace Ascenso.Application.Abstractions;

/// <summary>
/// Restringe la ejecución de un Command o Query en MediatR a los roles explícitamente autorizados.
/// Si Roles está vacío, exige únicamente que el usuario esté autenticado.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class AuthorizeRolesAttribute : Attribute
{
    public IReadOnlyCollection<RolUsuario> Roles { get; }

    public AuthorizeRolesAttribute(params RolUsuario[] roles)
    {
        Roles = roles;
    }
}
