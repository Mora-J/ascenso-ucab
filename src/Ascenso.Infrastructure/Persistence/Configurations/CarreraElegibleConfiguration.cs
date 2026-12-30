using Ascenso.Domain.SeedReferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ascenso.Infrastructure.Persistence.Configurations;

public sealed class CarreraElegibleConfiguration : IEntityTypeConfiguration<CarreraElegibleRef>
{
    public void Configure(EntityTypeBuilder<CarreraElegibleRef> builder)
    {
        builder.ToTable("carreras_elegibles", t =>
        {
            t.HasCheckConstraint(
                "ck_carreras_elegibles_matricula_positiva",
                "matricula_referencia_periodo > 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.UniversidadId)
            .HasColumnName("universidad_id")
            .IsRequired();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.MatriculaReferenciaPeriodo)
            .HasColumnName("matricula_referencia_periodo")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.HasIndex(x => new { x.UniversidadId, x.Nombre })
            .HasDatabaseName("ix_carreras_elegibles_universidad_nombre");
    }
}
