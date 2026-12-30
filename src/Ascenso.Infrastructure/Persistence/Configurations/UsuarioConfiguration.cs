using Ascenso.Domain.SeedReferences;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ascenso.Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<UsuarioRef>
{
    public void Configure(EntityTypeBuilder<UsuarioRef> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.Correo)
            .HasColumnName("correo")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.NombreCompleto)
            .HasColumnName("nombre_completo")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Rol)
            .HasColumnName("rol")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();
    }
}
