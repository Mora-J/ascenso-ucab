using Ascenso.Domain.Common;

namespace Ascenso.Domain.SeedReferences;

/// <summary>
/// Entidad de referencia de solo lectura para carreras elegibles con matrícula referencial USD (RF-14).
/// </summary>
public sealed class CarreraElegibleRef : Entity
{
    public Guid UniversidadId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public decimal MatriculaReferenciaPeriodo { get; private set; }

    private CarreraElegibleRef()
    {
    }

    private CarreraElegibleRef(
        Guid id,
        Guid universidadId,
        string nombre,
        decimal matriculaReferenciaPeriodo) : base(id)
    {
        if (universidadId == Guid.Empty)
        {
            throw new ArgumentException("La universidad asociada es obligatoria.", nameof(universidadId));
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre de la carrera es obligatorio.", nameof(nombre));
        }

        if (matriculaReferenciaPeriodo <= 0m || matriculaReferenciaPeriodo > MontoLimites.MaximoUsd)
        {
            throw new ArgumentException("La matrícula de referencia debe ser positiva y válida.", nameof(matriculaReferenciaPeriodo));
        }

        UniversidadId = universidadId;
        Nombre = nombre.Trim();
        MatriculaReferenciaPeriodo = Math.Round(matriculaReferenciaPeriodo, 2, MidpointRounding.AwayFromZero);
    }

    public static CarreraElegibleRef Crear(
        Guid id,
        Guid universidadId,
        string nombre,
        decimal matriculaReferenciaPeriodo)
        => new(id, universidadId, nombre, matriculaReferenciaPeriodo);
}
