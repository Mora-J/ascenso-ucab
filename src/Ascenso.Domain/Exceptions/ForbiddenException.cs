using Ascenso.Domain.Common;

namespace Ascenso.Domain.Exceptions;

/// <summary>
/// Operación no autorizada por rol, titularidad o confidencialidad (mapeada a HTTP 403 Forbidden).
/// </summary>
public sealed class ForbiddenException : DomainException
{
    public ForbiddenException(string message, string code = ErrorCodes.AccesoDenegado)
        : base(code, message)
    {
    }
}
