using Ascenso.Domain.Common;

namespace Ascenso.Application.Exceptions;

/// <summary>
/// Credenciales inválidas en POST /api/v1/auth/login (mapeada a HTTP 401 Unauthorized).
/// </summary>
public sealed class InvalidCredentialsException : Exception
{
    public string Code { get; }

    public InvalidCredentialsException(
        string message = "Correo o contraseña incorrectos.",
        string code = ErrorCodes.CredencialesInvalidas)
        : base(message)
    {
        Code = code;
    }
}
