namespace Ascenso.Domain.Exceptions;

/// <summary>
/// Violación de regla de negocio o invariante de dominio (mapeada a HTTP 422 Unprocessable Entity).
/// </summary>
public sealed class DomainRuleViolationException : DomainException
{
    public DomainRuleViolationException(string code, string message)
        : base(code, message)
    {
    }
}
