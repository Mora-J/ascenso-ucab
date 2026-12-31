using System.Reflection;
using Ascenso.Domain.Auditoria;
using Ascenso.Domain.Common;
using Ascenso.Domain.Enums;
using Ascenso.Domain.Exceptions;
using Ascenso.Domain.Repositories;
using Ascenso.Domain.ValueObjects;

namespace Ascenso.Domain.Tests.Auditoria;

/// <summary>
/// Pruebas unitarias puras para RF-35 (CP-U-51, CP-U-52, CP-U-53 y CP-U-06 parcial sobre JustificacionDecision).
/// </summary>
public sealed class RegistroAuditoriaTests
{
    private static readonly DateTimeOffset FechaFijaUtc =
        new(2026, 12, 30, 20, 15, 0, TimeSpan.Zero);

    private static readonly Guid PostulacionIdValido = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid BecaIdValido = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid EstudianteIdValido = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid PeriodoIdValido = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private static readonly Guid ActorIdValido = Guid.Parse("55555555-5555-5555-5555-555555555555");

    // --- CP-U-06 (parcial): JustificacionDecision ---

    [Fact]
    public void CP_U_06_JustificacionDecision_Crear_Recorta_Espacios_Y_Expone_Constantes_Estandar()
    {
        var justificacion = JustificacionDecision.Crear("  Otorgada por excelencia académica.  ");

        Assert.Equal("Otorgada por excelencia académica.", justificacion.Texto);
        Assert.Equal("Otorgada por excelencia académica.", justificacion.ToString());
        Assert.False(string.IsNullOrWhiteSpace(JustificacionDecision.AceptacionEstandar.Texto));
        Assert.False(string.IsNullOrWhiteSpace(JustificacionDecision.RechazoPostulanteEstandar.Texto));
        Assert.False(string.IsNullOrWhiteSpace(JustificacionDecision.VencimientoAutomaticoEstandar.Texto));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\r\n")]
    public void CP_U_06_JustificacionDecision_Rechaza_Texto_Vacio_O_Espacios(string? textoInvalido)
    {
        var ex = Assert.Throws<DomainRuleViolationException>(() => JustificacionDecision.Crear(textoInvalido));
        Assert.Equal(ErrorCodes.JustificacionObligatoria, ex.Code);
    }

    [Fact]
    public void CP_U_06_JustificacionDecision_Rechaza_Texto_Mayor_Al_Limite()
    {
        var textoExcedido = new string('a', JustificacionDecision.MaximoCaracteres + 1);

        var ex = Assert.Throws<DomainRuleViolationException>(() => JustificacionDecision.Crear(textoExcedido));
        Assert.Equal(ErrorCodes.ValidacionEntrada, ex.Code);
    }

    // --- CP-U-51: Creación válida para los 3 tipos de actor ---

    [Fact]
    public void CP_U_51_Crear_Valido_Para_CoordinadorDePrograma()
    {
        var fechaConOffsetCaracas = new DateTimeOffset(2026, 12, 30, 16, 15, 0, TimeSpan.FromHours(-4));
        var justificacion = JustificacionDecision.Crear("Aprobada por mérito académico y disponibilidad.");

        var registro = RegistroAuditoria.Crear(
            postulacionId: PostulacionIdValido,
            becaId: BecaIdValido,
            estudianteId: EstudianteIdValido,
            periodoAcademicoId: PeriodoIdValido,
            tipoDecision: TipoDecisionAuditoria.Otorgamiento,
            estadoAnterior: "EnEvaluacion",
            estadoNuevo: "Otorgada",
            actorId: ActorIdValido,
            actorTipo: TipoActorAuditoria.CoordinadorDePrograma,
            actorEtiqueta: "  Coordinador Principal  ",
            fechaHoraUtc: fechaConOffsetCaracas,
            justificacion: justificacion);

        Assert.NotEqual(Guid.Empty, registro.Id);
        Assert.Equal(PostulacionIdValido, registro.PostulacionId);
        Assert.Equal(BecaIdValido, registro.BecaId);
        Assert.Equal(EstudianteIdValido, registro.EstudianteId);
        Assert.Equal(PeriodoIdValido, registro.PeriodoAcademicoId);
        Assert.Equal(TipoDecisionAuditoria.Otorgamiento, registro.TipoDecision);
        Assert.Equal("EnEvaluacion", registro.EstadoAnterior);
        Assert.Equal("Otorgada", registro.EstadoNuevo);
        Assert.Equal(ActorIdValido, registro.ActorId);
        Assert.Equal(TipoActorAuditoria.CoordinadorDePrograma, registro.ActorTipo);
        Assert.Equal("Coordinador Principal", registro.ActorEtiqueta);
        Assert.Equal(TimeSpan.Zero, registro.FechaHoraUtc.Offset);
        Assert.Equal(FechaFijaUtc, registro.FechaHoraUtc);
        Assert.Equal(justificacion, registro.Justificacion);
    }

    [Fact]
    public void CP_U_51_Crear_Valido_Para_Postulante()
    {
        var registro = RegistroAuditoria.Crear(
            postulacionId: PostulacionIdValido,
            becaId: BecaIdValido,
            estudianteId: EstudianteIdValido,
            periodoAcademicoId: PeriodoIdValido,
            tipoDecision: TipoDecisionAuditoria.AceptacionOferta,
            estadoAnterior: "Otorgada",
            estadoNuevo: "Activa",
            actorId: EstudianteIdValido,
            actorTipo: TipoActorAuditoria.Postulante,
            actorEtiqueta: "Ana Sofía Pérez (Postulante)",
            fechaHoraUtc: FechaFijaUtc,
            justificacion: JustificacionDecision.AceptacionEstandar);

        Assert.NotEqual(Guid.Empty, registro.Id);
        Assert.Equal(TipoActorAuditoria.Postulante, registro.ActorTipo);
        Assert.Equal(EstudianteIdValido, registro.ActorId);
        Assert.Equal(TipoDecisionAuditoria.AceptacionOferta, registro.TipoDecision);
        Assert.Equal(JustificacionDecision.AceptacionEstandar, registro.Justificacion);
    }

    [Fact]
    public void CP_U_51_Crear_Valido_Para_SistemaVencimientoAutomatico()
    {
        var registro = RegistroAuditoria.Crear(
            postulacionId: PostulacionIdValido,
            becaId: BecaIdValido,
            estudianteId: EstudianteIdValido,
            periodoAcademicoId: PeriodoIdValido,
            tipoDecision: TipoDecisionAuditoria.VencimientoAutomatico,
            estadoAnterior: "Otorgada",
            estadoNuevo: "Rechazada",
            actorId: null,
            actorTipo: TipoActorAuditoria.SistemaVencimientoAutomatico,
            actorEtiqueta: RegistroAuditoria.EtiquetaSistemaVencimientoAutomatico,
            fechaHoraUtc: FechaFijaUtc,
            justificacion: JustificacionDecision.VencimientoAutomaticoEstandar);

        Assert.NotEqual(Guid.Empty, registro.Id);
        Assert.Null(registro.ActorId);
        Assert.Equal(TipoActorAuditoria.SistemaVencimientoAutomatico, registro.ActorTipo);
        Assert.Equal("Sistema (Vencimiento automático)", registro.ActorEtiqueta);
        Assert.Equal(TipoDecisionAuditoria.VencimientoAutomatico, registro.TipoDecision);
        Assert.Equal(JustificacionDecision.VencimientoAutomaticoEstandar, registro.Justificacion);
    }

    [Fact]
    public void CP_U_51_Crear_Valido_Sin_BecaId_Para_RechazoNoSeleccion()
    {
        var registro = RegistroAuditoria.Crear(
            postulacionId: PostulacionIdValido,
            becaId: null,
            estudianteId: EstudianteIdValido,
            periodoAcademicoId: PeriodoIdValido,
            tipoDecision: TipoDecisionAuditoria.RechazoNoSeleccion,
            estadoAnterior: "EnEvaluacion",
            estadoNuevo: "Rechazada",
            actorId: ActorIdValido,
            actorTipo: TipoActorAuditoria.CoordinadorDePrograma,
            actorEtiqueta: "Coordinador Principal",
            fechaHoraUtc: FechaFijaUtc,
            justificacion: JustificacionDecision.Crear("Puntuación consolidada por debajo de la línea de corte."));

        Assert.Null(registro.BecaId);
        Assert.Equal(TipoDecisionAuditoria.RechazoNoSeleccion, registro.TipoDecision);
    }

    // --- CP-U-52: Rechazo ante datos obligatorios faltantes o inválidos ---

    [Fact]
    public void CP_U_52_Crear_Rechaza_Justificacion_Nula()
    {
        var ex = Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                justificacion: null!));

        Assert.Equal(ErrorCodes.JustificacionObligatoria, ex.Code);
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_PostulacionId_Vacio()
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                Guid.Empty,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_BecaId_Guid_Empty()
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                Guid.Empty,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_EstudianteId_Y_PeriodoId_Vacios()
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                null,
                Guid.Empty,
                PeriodoIdValido,
                TipoDecisionAuditoria.RechazoNoSeleccion,
                "EnEvaluacion",
                "Rechazada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));

        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                null,
                EstudianteIdValido,
                Guid.Empty,
                TipoDecisionAuditoria.RechazoNoSeleccion,
                "EnEvaluacion",
                "Rechazada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CP_U_52_Crear_Rechaza_ActorEtiqueta_Vacia(string etiquetaInvalida)
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                etiquetaInvalida,
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_Estados_Vacios()
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "   ",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));

        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "   ",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
    }

    [Theory]
    [InlineData("Retirada")]
    [InlineData("Renovada")]
    [InlineData("Suspendida")]
    [InlineData("Revocada")]
    [InlineData("Concluida")]
    [InlineData("Anulada")]
    [InlineData("Cancelada")]
    public void CP_U_52_Crear_Rechaza_Estados_Prohibidos_Del_Nivel_B(string estadoProhibido)
    {
        var exAnterior = Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                estadoProhibido,
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
        Assert.Equal(ErrorCodes.ValidacionEntrada, exAnterior.Code);

        var exNuevo = Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                estadoProhibido,
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
        Assert.Equal(ErrorCodes.ValidacionEntrada, exNuevo.Code);
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_Estados_Mayores_Al_Limite()
    {
        var estadoExcedido = new string('E', RegistroAuditoria.MaximoLongitudEstado + 1);

        var exAnterior = Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                estadoExcedido,
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
        Assert.Equal(ErrorCodes.ValidacionEntrada, exAnterior.Code);

        var exNuevo = Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                estadoExcedido,
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
        Assert.Equal(ErrorCodes.ValidacionEntrada, exNuevo.Code);
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_ActorEtiqueta_Mayor_Al_Limite()
    {
        var etiquetaExcedida = new string('A', RegistroAuditoria.MaximoLongitudEtiquetaActor + 1);

        var ex = Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                etiquetaExcedida,
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
        Assert.Equal(ErrorCodes.ValidacionEntrada, ex.Code);
    }

    [Theory]
    [InlineData(TipoActorAuditoria.CoordinadorDePrograma)]
    [InlineData(TipoActorAuditoria.Postulante)]
    public void CP_U_52_Crear_Rechaza_ActorHumano_Sin_ActorId(TipoActorAuditoria actorHumano)
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                actorId: null,
                actorHumano,
                "Actor Humano",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));

        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                actorId: Guid.Empty,
                actorHumano,
                "Actor Humano",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_SistemaVencimientoAutomatico_Con_ActorId_No_Nulo()
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.VencimientoAutomatico,
                "Otorgada",
                "Rechazada",
                actorId: ActorIdValido,
                TipoActorAuditoria.SistemaVencimientoAutomatico,
                RegistroAuditoria.EtiquetaSistemaVencimientoAutomatico,
                FechaFijaUtc,
                JustificacionDecision.VencimientoAutomaticoEstandar));
    }

    [Fact]
    public void CP_U_52_Crear_Rechaza_FechaHoraUtc_Default_Y_Enums_Invalidos()
    {
        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                fechaHoraUtc: default,
                JustificacionDecision.Crear("Motivo válido.")));

        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                (TipoDecisionAuditoria)999,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                TipoActorAuditoria.CoordinadorDePrograma,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));

        Assert.Throws<DomainRuleViolationException>(() =>
            RegistroAuditoria.Crear(
                PostulacionIdValido,
                BecaIdValido,
                EstudianteIdValido,
                PeriodoIdValido,
                TipoDecisionAuditoria.Otorgamiento,
                "EnEvaluacion",
                "Otorgada",
                ActorIdValido,
                (TipoActorAuditoria)999,
                "Coordinador Principal",
                FechaFijaUtc,
                JustificacionDecision.Crear("Motivo válido.")));
    }

    // --- CP-U-53: Inmutabilidad estructural de RegistroAuditoria e IRegistroAuditoriaRepository ---

    [Fact]
    public void CP_U_53_RegistroAuditoria_No_Expone_Setters_Publicos_Ni_Metodos_Mutadores()
    {
        var type = typeof(RegistroAuditoria);

        var publicSetters = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.SetMethod is { IsPublic: true })
            .Select(p => p.Name)
            .ToList();

        Assert.Empty(publicSetters);

        var declaredPublicInstanceMethods = type
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .Select(m => m.Name)
            .ToList();

        Assert.Empty(declaredPublicInstanceMethods);

        var publicConstructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
        Assert.Empty(publicConstructors);
    }

    [Fact]
    public void CP_U_53_IRegistroAuditoriaRepository_No_Expone_Update_Ni_Delete()
    {
        var repoType = typeof(IRegistroAuditoriaRepository);
        var methods = repoType.GetMethods(BindingFlags.Public | BindingFlags.Instance);

        var forbiddenKeywords = new[]
        {
            "Update",
            "Delete",
            "Remove",
            "Modify",
            "Edit",
            "Clear",
            "Purge",
            "Truncate"
        };

        var violations = methods
            .Where(m => forbiddenKeywords.Any(
                kw => m.Name.Contains(kw, StringComparison.OrdinalIgnoreCase)))
            .Select(m => m.Name)
            .ToList();

        Assert.Empty(violations);

        var methodNames = methods.Select(m => m.Name).OrderBy(n => n).ToArray();
        Assert.Equal(["AddAsync", "GetByPostulacionIdAsync"], methodNames);
    }
}
