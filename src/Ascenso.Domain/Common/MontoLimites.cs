namespace Ascenso.Domain.Common;

/// <summary>
/// Límites superiores de validación compatibles con numeric(18,2) en PostgreSQL (CP-I-06).
/// </summary>
public static class MontoLimites
{
    public const decimal MaximoUsd = 999_999_999_999.99m;
    public const long MaximoDocumentoBytes = 5_242_880L;
}
