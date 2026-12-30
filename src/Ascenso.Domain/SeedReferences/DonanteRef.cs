using Ascenso.Domain.Common;

namespace Ascenso.Domain.SeedReferences;

/// <summary>
/// Entidad de referencia de solo lectura para donantes precargados (RF-13).
/// </summary>
public sealed class DonanteRef : Entity
{
    public string Nombre { get; private set; } = string.Empty;
    public bool Activo { get; private set; }

    private DonanteRef()
    {
    }

    private DonanteRef(Guid id, string nombre, bool activo) : base(id)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del donante es obligatorio.", nameof(nombre));
        }

        Nombre = nombre.Trim();
        Activo = activo;
    }

    public static DonanteRef Crear(Guid id, string nombre, bool activo = true)
        => new(id, nombre, activo);
}
