using Ascenso.Domain.SeedReferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ascenso.Infrastructure.Persistence.Configurations;

public sealed class PeriodoAcademicoConfiguration : IEntityTypeConfiguration<PeriodoAcademicoRef>
{
    public void Configure(EntityTypeBuilder<PeriodoAcademicoRef> builder)
    {
        builder.ToTable("periodos_academicos", t =>
        {
            t.HasCheckConstraint(
                "ck_periodos_academicos_rango_fechas",
                "fecha_fin > fecha_inicio");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Codigo)
            .HasColumnName("codigo")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.FechaInicio)
            .HasColumnName("fecha_inicio")
            .IsRequired();

        builder.Property(x => x.FechaFin)
            .HasColumnName("fecha_fin")
            .IsRequired();

        builder.Property(x => x.EsActual)
            .HasColumnName("es_actual")
            .IsRequired();

        builder.HasIndex(x => x.Codigo)
            .IsUnique()
            .HasDatabaseName("ux_periodos_academicos_codigo");
    }
}
