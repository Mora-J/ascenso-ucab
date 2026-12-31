using Ascenso.Domain.Auditoria;
using Ascenso.Domain.SeedReferences;
using Ascenso.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ascenso.Infrastructure.Persistence.Configurations;

public sealed class RegistroAuditoriaConfiguration : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.ToTable("registros_auditoria", table =>
        {
            table.HasCheckConstraint(
                "ck_registros_auditoria_justificacion_no_vacia",
                "LENGTH(TRIM(justificacion)) > 0");
            table.HasCheckConstraint(
                "ck_registros_auditoria_estado_anterior_no_vacio",
                "LENGTH(TRIM(estado_anterior)) > 0");
            table.HasCheckConstraint(
                "ck_registros_auditoria_estado_nuevo_no_vacio",
                "LENGTH(TRIM(estado_nuevo)) > 0");
            table.HasCheckConstraint(
                "ck_registros_auditoria_actor_etiqueta_no_vacia",
                "LENGTH(TRIM(actor_etiqueta)) > 0");
            table.HasCheckConstraint(
                "ck_registros_auditoria_tipo_decision_nivel_a",
                "tipo_decision IN ('Otorgamiento', 'RechazoNoSeleccion', 'AceptacionOferta', 'RechazoOferta', 'VencimientoAutomatico')");
            table.HasCheckConstraint(
                "ck_registros_auditoria_actor_tipo_nivel_a",
                "actor_tipo IN ('CoordinadorDePrograma', 'Postulante', 'SistemaVencimientoAutomatico')");
        });

        builder.Ignore(x => x.DomainEvents);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        // Sin FK física todavía hacia postulaciones ni becas (desarrollo en paralelo antes de RF-01/RF-15).
        builder.Property(x => x.PostulacionId)
            .HasColumnName("postulacion_id")
            .IsRequired();

        builder.Property(x => x.BecaId)
            .HasColumnName("beca_id")
            .IsRequired(false);

        builder.Property(x => x.EstudianteId)
            .HasColumnName("estudiante_id")
            .IsRequired();

        builder.Property(x => x.PeriodoAcademicoId)
            .HasColumnName("periodo_id")
            .IsRequired();

        builder.Property(x => x.TipoDecision)
            .HasColumnName("tipo_decision")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.EstadoAnterior)
            .HasColumnName("estado_anterior")
            .HasMaxLength(RegistroAuditoria.MaximoLongitudEstado)
            .IsRequired();

        builder.Property(x => x.EstadoNuevo)
            .HasColumnName("estado_nuevo")
            .HasMaxLength(RegistroAuditoria.MaximoLongitudEstado)
            .IsRequired();

        builder.Property(x => x.ActorId)
            .HasColumnName("actor_id")
            .IsRequired(false);

        builder.Property(x => x.ActorTipo)
            .HasColumnName("actor_tipo")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ActorEtiqueta)
            .HasColumnName("actor_etiqueta")
            .HasMaxLength(RegistroAuditoria.MaximoLongitudEtiquetaActor)
            .IsRequired();

        builder.Property(x => x.FechaHoraUtc)
            .HasColumnName("fecha_hora_utc")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.Justificacion)
            .HasColumnName("justificacion")
            .HasColumnType("text")
            .HasConversion(
                justificacion => justificacion.Texto,
                texto => JustificacionDecision.Crear(texto))
            .IsRequired();

        builder.HasOne<UsuarioRef>()
            .WithMany()
            .HasForeignKey(x => x.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PeriodoAcademicoRef>()
            .WithMany()
            .HasForeignKey(x => x.PeriodoAcademicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<UsuarioRef>()
            .WithMany()
            .HasForeignKey(x => x.ActorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PostulacionId, x.FechaHoraUtc, x.Id })
            .HasDatabaseName("ix_registros_auditoria_postulacion_fecha");

        builder.HasIndex(x => x.BecaId)
            .HasDatabaseName("ix_registros_auditoria_beca_id");
    }
}
