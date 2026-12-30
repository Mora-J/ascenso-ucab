using Ascenso.Domain.Common;

namespace Ascenso.Domain.SeedReferences;

/// <summary>
/// Entidad de referencia de solo lectura para el periodo académico actual precargado (RF-38).
/// </summary>
public sealed class PeriodoAcademicoRef : Entity
{
    public string Codigo { get; private set; } = string.Empty;
    public DateOnly FechaInicio { get; private set; }
    public DateOnly FechaFin { get; private set; }
    public bool EsActual { get; private set; }

    private PeriodoAcademicoRef()
    {
    }

    private PeriodoAcademicoRef(
        Guid id,
        string codigo,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        bool esActual) : base(id)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("El código del periodo académico es obligatorio.", nameof(codigo));
        }

        if (fechaFin <= fechaInicio)
        {
            throw new ArgumentException("La fecha de fin del periodo debe ser posterior a la fecha de inicio.", nameof(fechaFin));
        }

        Codigo = codigo.Trim();
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
        EsActual = esActual;
    }

    public static PeriodoAcademicoRef Crear(
        Guid id,
        string codigo,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        bool esActual = true)
        => new(id, codigo, fechaInicio, fechaFin, esActual);
}
