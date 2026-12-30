using Ascenso.Domain.Common;

namespace Ascenso.Application.Exceptions;

/// <summary>
/// Solicitud sin sesión autenticada válida (mapeada a HTTP 401 Unauthorized).
/// Se distingue de ForbiddenException (403), que aplica a usuarios autenticados sin permiso.
/// </summary>
public sealed class NotAuthenticatedException : Exception
{
    public string Code { get; }

    public NotAuthenticatedException(
        string message = "Se requiere una sesión autenticada válida para esta operación.",
        string code = ErrorCodes.CredencialesInvalidas)
        : base(message)
    {
        Code = code;
    }
}
