using Ascenso.Domain.Common;
using Ascenso.Domain.Exceptions;

namespace Ascenso.Domain.ValueObjects;

/// <summary>
/// Value Object inmutable que garantiza una justificación textual no vacía para decisiones auditables (RF-15, RF-16, RF-35).
/// </summary>
public sealed record JustificacionDecision
{
    public const int MaximoCaracteres = 2000;

    public static readonly JustificacionDecision AceptacionEstandar =
        new("El postulante aceptó formalmente la oferta de beca.");

    public static readonly JustificacionDecision RechazoPostulanteEstandar =
        new("El postulante rechazó formalmente la oferta de beca sin indicar un motivo adicional.");

    public static readonly JustificacionDecision VencimientoAutomaticoEstandar =
        new("La oferta de beca venció automáticamente al superarse la fecha límite de aceptación.");

    public string Texto { get; }

    private JustificacionDecision(string texto)
    {
        Texto = texto;
    }

    public static JustificacionDecision Crear(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.JustificacionObligatoria,
                "La justificación de la decisión es obligatoria y no puede estar vacía.");
        }

        var normalizada = texto.Trim();
        if (normalizada.Length > MaximoCaracteres)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.JustificacionObligatoria,
                $"La justificación de la decisión no puede superar los {MaximoCaracteres} caracteres.");
        }

        return new JustificacionDecision(normalizada);
    }

    public override string ToString() => Texto;
}
