namespace Ascenso.Api.Configuration;

/// <summary>
/// Validación fail-fast de la configuración obligatoria. Los secretos no viven en appsettings.json:
/// se suministran por variables de entorno o por el archivo .env local (ignorado por Git, ver .env.example).
/// </summary>
public static class StartupValidation
{
    public const int MinimoLongitudJwtSecret = 32;

    public static void EnsureRequiredConfiguration(IConfiguration configuration)
    {
        var problemas = new List<string>();

        if (string.IsNullOrWhiteSpace(configuration.GetConnectionString("Postgres")))
        {
            problemas.Add("ConnectionStrings:Postgres (variable ConnectionStrings__Postgres)");
        }

        var jwtSecret = configuration["Jwt:Secret"];
        if (string.IsNullOrWhiteSpace(jwtSecret) || jwtSecret.Length < MinimoLongitudJwtSecret)
        {
            problemas.Add($"Jwt:Secret con al menos {MinimoLongitudJwtSecret} caracteres (variable Jwt__Secret)");
        }

        if (problemas.Count > 0)
        {
            throw new InvalidOperationException(
                "Configuración obligatoria ausente o inválida: " + string.Join("; ", problemas) +
                ". Defínala como variable de entorno o en el archivo .env (copiar desde .env.example).");
        }
    }
}
