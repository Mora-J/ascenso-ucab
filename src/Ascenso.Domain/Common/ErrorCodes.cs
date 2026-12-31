namespace Ascenso.Domain.Common;

/// <summary>
/// Códigos de error transversales oficiales según docs/contracts/error-codes.md.
/// </summary>
public static class ErrorCodes
{
    public const string ValidacionEntrada = "VALIDACION_ENTRADA";
    public const string CredencialesInvalidas = "CREDENCIALES_INVALIDAS";
    public const string AccesoDenegado = "ACCESO_DENEGADO";
    public const string DatosSocioeconomicosRestringidos = "DATOS_SOCIOECONOMICOS_RESTRINGIDOS";
    public const string RecursoNoEncontrado = "RECURSO_NO_ENCONTRADO";
    public const string ConcurrenciaConflicto = "CONCURRENCIA_CONFLICTO";
    public const string RegistroDuplicado = "REGISTRO_DUPLICADO";
    public const string ErrorInterno = "ERROR_INTERNO";
    public const string JustificacionObligatoria = "JUSTIFICACION_OBLIGATORIA";
    public const string AuditoriaInmutable = "AUDITORIA_INMUTABLE";
}
