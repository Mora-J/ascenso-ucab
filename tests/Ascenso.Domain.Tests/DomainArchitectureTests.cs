using System.Reflection;
using System.Text.RegularExpressions;
using Ascenso.Domain.Common;

namespace Ascenso.Domain.Tests;

/// <summary>
/// CP-U-01: Pureza estricta del ensamblado Ascenso.Domain y prohibición de reloj de sistema / estados Nivel B.
/// </summary>
public sealed class DomainArchitectureTests
{
    private static readonly string[] ForbiddenReferencePrefixes =
    [
        "Microsoft.EntityFrameworkCore",
        "Npgsql",
        "Microsoft.AspNetCore",
        "MediatR",
        "FluentValidation",
        "MailKit",
        "MimeKit",
        "Firebase",
        "Google.",
        "System.Net.Http",
        "Swashbuckle",
        "Microsoft.IdentityModel",
        "System.IdentityModel"
    ];

    private static readonly string[] ForbiddenClockUsages =
    [
        "DateTime.UtcNow",
        "DateTime.Now",
        "DateTimeOffset.UtcNow",
        "DateTimeOffset.Now"
    ];

    private static readonly string[] ProhibitedNivelBStates =
    [
        "Retirada",
        "Renovada",
        "Suspendida",
        "Revocada",
        "Concluida",
        "Anulada",
        "Cancelada"
    ];

    [Fact]
    public void CP_U_01_Ascenso_Domain_No_Debe_Referenciar_Paquetes_De_Infraestructura_Ni_Web()
    {
        var domainAssembly = typeof(IClock).Assembly;
        var referencedNames = domainAssembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .ToList();

        var violations = referencedNames
            .Where(name => ForbiddenReferencePrefixes.Any(
                prefix => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        Assert.Empty(violations);
    }

    [Fact]
    public void CP_U_01_Ascenso_Domain_No_Debe_Invocar_Reloj_Del_Sistema_Directamente()
    {
        var domainDir = LocateDomainSourceDirectory();
        Assert.True(Directory.Exists(domainDir), $"No se encontró el directorio fuente de dominio: {domainDir}");

        var csFiles = Directory
            .EnumerateFiles(domainDir, "*.cs", SearchOption.AllDirectories)
            .Where(path =>
                !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) &&
                !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.NotEmpty(csFiles);

        var violations = new List<string>();
        foreach (var file in csFiles)
        {
            var content = StripComments(File.ReadAllText(file));
            foreach (var forbidden in ForbiddenClockUsages)
            {
                if (content.Contains(forbidden, StringComparison.Ordinal))
                {
                    violations.Add($"{Path.GetRelativePath(domainDir, file)} usa {forbidden}");
                }
            }
        }

        Assert.Empty(violations);
    }

    [Fact]
    public void CP_U_01_Ascenso_Domain_No_Debe_Definir_Estados_Prohibidos_Del_Nivel_B()
    {
        var domainAssembly = typeof(IClock).Assembly;
        var enumTypes = domainAssembly.GetTypes().Where(t => t.IsEnum).ToList();

        var violations = new List<string>();
        foreach (var enumType in enumTypes)
        {
            foreach (var name in Enum.GetNames(enumType))
            {
                if (ProhibitedNivelBStates.Contains(name, StringComparer.OrdinalIgnoreCase))
                {
                    violations.Add($"{enumType.Name}.{name}");
                }
            }
        }

        Assert.Empty(violations);
    }

    [Fact]
    public void CP_U_01_Ascenso_Domain_Tests_Debe_Referenciar_Unicamente_Ascenso_Domain()
    {
        var testAssembly = Assembly.GetExecutingAssembly();
        var referencedAscensoAssemblies = testAssembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .Where(name => name.StartsWith("Ascenso.", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.Single(referencedAscensoAssemblies);
        Assert.Equal("Ascenso.Domain", referencedAscensoAssemblies[0]);
    }

    private static string LocateDomainSourceDirectory()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 8 && current is not null; i++)
        {
            var candidate = Path.Combine(current.FullName, "src", "Ascenso.Domain");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("No se pudo localizar src/Ascenso.Domain desde el directorio de pruebas.");
    }

    private static string StripComments(string source)
    {
        var withoutBlockComments = Regex.Replace(source, @"/\*[\s\S]*?\*/", string.Empty);
        return Regex.Replace(withoutBlockComments, @"//.*?$", string.Empty, RegexOptions.Multiline);
    }
}
