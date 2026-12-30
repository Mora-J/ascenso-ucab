namespace Ascenso.Api.Configuration;

/// <summary>
/// Carga variables desde el archivo .env en la raíz del repositorio sin sobrescribir
/// variables ya definidas en el entorno del proceso o en pruebas de integración.
/// </summary>
public static class DotEnvLoader
{
    public static void LoadFromRepositoryRoot()
    {
        var envFilePath = FindEnvFile(Directory.GetCurrentDirectory())
            ?? FindEnvFile(AppContext.BaseDirectory);

        if (envFilePath is null || !File.Exists(envFilePath))
        {
            return;
        }

        foreach (var rawLine in File.ReadAllLines(envFilePath))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim();

            if (value.Length >= 2 &&
                ((value.StartsWith('"') && value.EndsWith('"')) ||
                 (value.StartsWith('\'') && value.EndsWith('\''))))
            {
                value = value[1..^1];
            }

            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }

    private static string? FindEnvFile(string startDirectory)
    {
        var current = new DirectoryInfo(startDirectory);
        for (var i = 0; i < 8 && current is not null; i++)
        {
            var candidate = Path.Combine(current.FullName, ".env");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        return null;
    }
}
