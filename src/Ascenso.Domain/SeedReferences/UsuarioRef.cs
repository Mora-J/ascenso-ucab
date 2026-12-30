using Ascenso.Domain.Common;
using Ascenso.Domain.Enums;

namespace Ascenso.Domain.SeedReferences;

/// <summary>
/// Entidad de referencia de solo lectura para usuarios precargados por rol (RF-37, sin 2FA).
/// </summary>
public sealed class UsuarioRef : Entity
{
    public string Correo { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string NombreCompleto { get; private set; } = string.Empty;
    public RolUsuario Rol { get; private set; }

    private UsuarioRef()
    {
    }

    private UsuarioRef(
        Guid id,
        string correo,
        string passwordHash,
        string nombreCompleto,
        RolUsuario rol) : base(id)
    {
        if (string.IsNullOrWhiteSpace(correo))
        {
            throw new ArgumentException("El correo del usuario es obligatorio.", nameof(correo));
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("El hash de contraseña es obligatorio.", nameof(passwordHash));
        }

        if (string.IsNullOrWhiteSpace(nombreCompleto))
        {
            throw new ArgumentException("El nombre completo del usuario es obligatorio.", nameof(nombreCompleto));
        }

        if (!Enum.IsDefined(rol))
        {
            throw new ArgumentException("El rol de usuario no es válido.", nameof(rol));
        }

        Correo = correo.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        NombreCompleto = nombreCompleto.Trim();
        Rol = rol;
    }

    public static UsuarioRef Crear(
        Guid id,
        string correo,
        string passwordHash,
        string nombreCompleto,
        RolUsuario rol)
        => new(id, correo, passwordHash, nombreCompleto, rol);
}
