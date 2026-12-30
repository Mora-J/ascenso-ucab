using Ascenso.Domain.SeedReferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ascenso.Infrastructure.Persistence.Configurations;

public sealed class UniversidadAliadaConfiguration : IEntityTypeConfiguration<UniversidadAliadaRef>
{
    public void Configure(EntityTypeBuilder<UniversidadAliadaRef> builder)
    {
        builder.ToTable("universidades_aliadas");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.ConvenioActivo)
            .HasColumnName("convenio_activo")
            .IsRequired();

        builder.HasMany(x => x.Carreras)
            .WithOne()
            .HasForeignKey(c => c.UniversidadId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(x => x.Carreras)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
