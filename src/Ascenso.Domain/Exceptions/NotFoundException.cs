using Ascenso.Domain.Common;

namespace Ascenso.Domain.Exceptions;

/// <summary>
/// Recurso de dominio inexistente (mapeada a HTTP 404 Not Found).
/// </summary>
public sealed class NotFoundException : DomainException
{
    public NotFoundException(string message, string code = ErrorCodes.RecursoNoEncontrado)
        : base(code, message)
    {
    }
}
