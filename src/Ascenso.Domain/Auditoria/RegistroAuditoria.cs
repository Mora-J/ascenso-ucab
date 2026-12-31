using Ascenso.Domain.Common;
using Ascenso.Domain.Enums;
using Ascenso.Domain.Exceptions;
using Ascenso.Domain.ValueObjects;

namespace Ascenso.Domain.Auditoria;

/// <summary>
/// Agregado raíz estrictamente inmutable (append-only) para la trazabilidad de decisiones (RF-35, DDD Sección 3.7).
/// No expone propiedades con set público ni métodos mutadores de estado.
/// </summary>
public sealed class RegistroAuditoria : AggregateRoot
{
    public const string EtiquetaSistemaVencimientoAutomatico = "Sistema (Vencimiento automático)";
    public const int MaximoLongitudEstado = 50;
    public const int MaximoLongitudEtiquetaActor = 200;

    private static readonly HashSet<string> EstadosProhibidosNivelB = new(StringComparer.OrdinalIgnoreCase)
    {
        "Retirada",
        "Renovada",
        "Suspendida",
        "Revocada",
        "Concluida",
        "Anulada",
        "Cancelada"
    };

    public Guid PostulacionId { get; private init; }
    public Guid? BecaId { get; private init; }
    public Guid EstudianteId { get; private init; }
    public Guid PeriodoAcademicoId { get; private init; }
    public TipoDecisionAuditoria TipoDecision { get; private init; }
    public string EstadoAnterior { get; private init; } = string.Empty;
    public string EstadoNuevo { get; private init; } = string.Empty;
    public Guid? ActorId { get; private init; }
    public TipoActorAuditoria ActorTipo { get; private init; }
    public string ActorEtiqueta { get; private init; } = string.Empty;
    public DateTimeOffset FechaHoraUtc { get; private init; }
    public JustificacionDecision Justificacion { get; private init; } = null!;

    private RegistroAuditoria()
    {
    }

    private RegistroAuditoria(
        Guid id,
        Guid postulacionId,
        Guid? becaId,
        Guid estudianteId,
        Guid periodoAcademicoId,
        TipoDecisionAuditoria tipoDecision,
        string estadoAnterior,
        string estadoNuevo,
        Guid? actorId,
        TipoActorAuditoria actorTipo,
        string actorEtiqueta,
        DateTimeOffset fechaHoraUtc,
        JustificacionDecision justificacion)
        : base(id)
    {
        PostulacionId = postulacionId;
        BecaId = becaId;
        EstudianteId = estudianteId;
        PeriodoAcademicoId = periodoAcademicoId;
        TipoDecision = tipoDecision;
        EstadoAnterior = estadoAnterior;
        EstadoNuevo = estadoNuevo;
        ActorId = actorId;
        ActorTipo = actorTipo;
        ActorEtiqueta = actorEtiqueta;
        FechaHoraUtc = fechaHoraUtc;
        Justificacion = justificacion;
    }

    public static RegistroAuditoria Crear(
        Guid postulacionId,
        Guid? becaId,
        Guid estudianteId,
        Guid periodoAcademicoId,
        TipoDecisionAuditoria tipoDecision,
        string estadoAnterior,
        string estadoNuevo,
        Guid? actorId,
        TipoActorAuditoria actorTipo,
        string actorEtiqueta,
        DateTimeOffset fechaHoraUtc,
        JustificacionDecision justificacion)
    {
        if (postulacionId == Guid.Empty)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El identificador de la postulación es obligatorio para registrar auditoría.");
        }

        if (becaId.HasValue && becaId.Value == Guid.Empty)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El identificador de la beca no puede ser un UUID vacío.");
        }

        if (estudianteId == Guid.Empty)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El identificador del estudiante es obligatorio para registrar auditoría.");
        }

        if (periodoAcademicoId == Guid.Empty)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El identificador del periodo académico es obligatorio para registrar auditoría.");
        }

        if (!Enum.IsDefined(tipoDecision))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El tipo de decisión de auditoría especificado no es válido.");
        }

        if (string.IsNullOrWhiteSpace(estadoAnterior))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El estado anterior es obligatorio para registrar auditoría.");
        }

        var estadoAnteriorTrim = estadoAnterior.Trim();
        if (estadoAnteriorTrim.Length > MaximoLongitudEstado)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                $"El estado anterior no puede superar los {MaximoLongitudEstado} caracteres.");
        }

        if (EstadosProhibidosNivelB.Contains(estadoAnteriorTrim))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                $"El estado anterior '{estadoAnteriorTrim}' está prohibido en el alcance Nivel A.");
        }

        if (string.IsNullOrWhiteSpace(estadoNuevo))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El estado nuevo es obligatorio para registrar auditoría.");
        }

        var estadoNuevoTrim = estadoNuevo.Trim();
        if (estadoNuevoTrim.Length > MaximoLongitudEstado)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                $"El estado nuevo no puede superar los {MaximoLongitudEstado} caracteres.");
        }

        if (EstadosProhibidosNivelB.Contains(estadoNuevoTrim))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                $"El estado nuevo '{estadoNuevoTrim}' está prohibido en el alcance Nivel A.");
        }

        if (!Enum.IsDefined(actorTipo))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El tipo de actor de auditoría especificado no es válido.");
        }

        if (actorTipo == TipoActorAuditoria.SistemaVencimientoAutomatico)
        {
            if (actorId.HasValue)
            {
                throw new DomainRuleViolationException(
                    ErrorCodes.ValidacionEntrada,
                    "Los eventos automáticos del sistema no deben asociar un identificador de usuario humano.");
            }
        }
        else if (!actorId.HasValue || actorId.Value == Guid.Empty)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "El identificador del actor responsable es obligatorio para decisiones ejecutadas por un usuario.");
        }

        if (string.IsNullOrWhiteSpace(actorEtiqueta))
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "La etiqueta del actor responsable es obligatoria para registrar auditoría.");
        }

        var actorEtiquetaTrim = actorEtiqueta.Trim();
        if (actorEtiquetaTrim.Length > MaximoLongitudEtiquetaActor)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                $"La etiqueta del actor no puede superar los {MaximoLongitudEtiquetaActor} caracteres.");
        }

        if (fechaHoraUtc == default)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.ValidacionEntrada,
                "La marca temporal UTC provista por el reloj del sistema es obligatoria.");
        }

        if (justificacion is null)
        {
            throw new DomainRuleViolationException(
                ErrorCodes.JustificacionObligatoria,
                "La justificación de la decisión es obligatoria y no puede ser nula.");
        }

        return new RegistroAuditoria(
            Guid.NewGuid(),
            postulacionId,
            becaId,
            estudianteId,
            periodoAcademicoId,
            tipoDecision,
            estadoAnteriorTrim,
            estadoNuevoTrim,
            actorId,
            actorTipo,
            actorEtiquetaTrim,
            fechaHoraUtc.ToUniversalTime(),
            justificacion);
    }
}
