using Ascenso.Domain.Common;

namespace Ascenso.Domain.Exceptions;

/// <summary>
/// Conflicto de unicidad o concurrencia optimista xmin (mapeada a HTTP 409 Conflict).
/// </summary>
public sealed class ConflictException : DomainException
{
    public ConflictException(string message, string code = ErrorCodes.ConcurrenciaConflicto)
        : base(code, message)
    {
    }
}
