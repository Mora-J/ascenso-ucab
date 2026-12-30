using Ascenso.Domain.Common;

namespace Ascenso.Domain.SeedReferences;

/// <summary>
/// Entidad de referencia de solo lectura para universidades aliadas precargadas (RF-14).
/// </summary>
public sealed class UniversidadAliadaRef : Entity
{
    private readonly List<CarreraElegibleRef> _carreras = [];

    public string Nombre { get; private set; } = string.Empty;
    public bool ConvenioActivo { get; private set; }
    public IReadOnlyCollection<CarreraElegibleRef> Carreras => _carreras.AsReadOnly();

    private UniversidadAliadaRef()
    {
    }

    private UniversidadAliadaRef(Guid id, string nombre, bool convenioActivo) : base(id)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre de la universidad aliada es obligatorio.", nameof(nombre));
        }

        Nombre = nombre.Trim();
        ConvenioActivo = convenioActivo;
    }

    public static UniversidadAliadaRef Crear(Guid id, string nombre, bool convenioActivo = true)
        => new(id, nombre, convenioActivo);
}
