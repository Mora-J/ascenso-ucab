using Ascenso.Application.Abstractions;
using Ascenso.Domain.Enums;
using Ascenso.Domain.SeedReferences;
using Microsoft.EntityFrameworkCore;

namespace Ascenso.Infrastructure.Persistence.Seeds;

/// <summary>
/// Seeder idempotente de datos semilla del Nivel A (RF-13, RF-14, RF-37, RF-38) según DAS Sección 7.4.
/// </summary>
public sealed class DatabaseSeeder
{
    public const string DefaultSeedPassword = "Ascenso2026!";

    private static readonly Guid Periodo20262Id = Guid.Parse("10000000-0000-0000-0000-000000000001");

    private static readonly Guid DonanteHorizonteId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid DonanteEgresadosId = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid DonanteAlianzaTechId = Guid.Parse("20000000-0000-0000-0000-000000000003");

    private static readonly Guid UniversidadUcabId = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid UniversidadUsbId = Guid.Parse("30000000-0000-0000-0000-000000000002");
    private static readonly Guid UniversidadUcvId = Guid.Parse("30000000-0000-0000-0000-000000000003");

    private static readonly Guid CarreraUcabInfoId = Guid.Parse("40000000-0000-0000-0000-000000000001");
    private static readonly Guid CarreraUcabAdminId = Guid.Parse("40000000-0000-0000-0000-000000000002");
    private static readonly Guid CarreraUsbCompId = Guid.Parse("40000000-0000-0000-0000-000000000003");
    private static readonly Guid CarreraUcvEconId = Guid.Parse("40000000-0000-0000-0000-000000000004");

    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseSeeder(AppDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedPeriodoActualAsync(cancellationToken);
        await SeedDonantesAsync(cancellationToken);
        await SeedUniversidadesYCarrerasAsync(cancellationToken);
        await SeedUsuariosAsync(cancellationToken);
    }

    private async Task SeedPeriodoActualAsync(CancellationToken cancellationToken)
    {
        var exists = await _dbContext.PeriodosAcademicos
            .AnyAsync(p => p.Codigo == "2026-2", cancellationToken);

        if (exists)
        {
            return;
        }

        _dbContext.PeriodosAcademicos.Add(PeriodoAcademicoRef.Crear(
            Periodo20262Id,
            "2026-2",
            new DateOnly(2026, 9, 1),
            new DateOnly(2027, 1, 31),
            esActual: true));

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedDonantesAsync(CancellationToken cancellationToken)
    {
        var desired = new[]
        {
            (Id: DonanteHorizonteId, Nombre: "Fundación Horizonte"),
            (Id: DonanteEgresadosId, Nombre: "Egresados UCAB Promoción 2000"),
            (Id: DonanteAlianzaTechId, Nombre: "Alianza Tech Venezuela")
        };

        var existingNames = await _dbContext.Donantes
            .Select(d => d.Nombre.ToLower())
            .ToListAsync(cancellationToken);
        var existingSet = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var item in desired)
        {
            if (!existingSet.Contains(item.Nombre))
            {
                _dbContext.Donantes.Add(DonanteRef.Crear(item.Id, item.Nombre, activo: true));
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedUniversidadesYCarrerasAsync(CancellationToken cancellationToken)
    {
        var desiredUniversidades = new[]
        {
            (Id: UniversidadUcabId, Nombre: "UCAB"),
            (Id: UniversidadUsbId, Nombre: "USB"),
            (Id: UniversidadUcvId, Nombre: "UCV")
        };

        var existingUniversidades = await _dbContext.UniversidadesAliadas
            .ToDictionaryAsync(u => u.Nombre.ToLower(), u => u.Id, cancellationToken);

        foreach (var uni in desiredUniversidades)
        {
            if (!existingUniversidades.ContainsKey(uni.Nombre.ToLowerInvariant()))
            {
                _dbContext.UniversidadesAliadas.Add(UniversidadAliadaRef.Crear(uni.Id, uni.Nombre, convenioActivo: true));
                existingUniversidades[uni.Nombre.ToLowerInvariant()] = uni.Id;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var desiredCarreras = new[]
        {
            (Id: CarreraUcabInfoId, UniNombre: "ucab", Nombre: "Ingeniería Informática", Matricula: 2400.00m),
            (Id: CarreraUcabAdminId, UniNombre: "ucab", Nombre: "Administración", Matricula: 2000.00m),
            (Id: CarreraUsbCompId, UniNombre: "usb", Nombre: "Ingeniería de Computación", Matricula: 1800.00m),
            (Id: CarreraUcvEconId, UniNombre: "ucv", Nombre: "Economía", Matricula: 1500.00m)
        };

        var existingCarreras = await _dbContext.CarrerasElegibles
            .Select(c => new { c.UniversidadId, NombreLower = c.Nombre.ToLower() })
            .ToListAsync(cancellationToken);

        foreach (var carrera in desiredCarreras)
        {
            var uniId = existingUniversidades[carrera.UniNombre];
            var exists = existingCarreras.Any(
                c => c.UniversidadId == uniId && c.NombreLower == carrera.Nombre.ToLowerInvariant());

            if (!exists)
            {
                _dbContext.CarrerasElegibles.Add(CarreraElegibleRef.Crear(
                    carrera.Id,
                    uniId,
                    carrera.Nombre,
                    carrera.Matricula));
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedUsuariosAsync(CancellationToken cancellationToken)
    {
        var desiredUsers = new[]
        {
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000001"), Correo: "coord1@ascenso.org", Nombre: "Coordinador Principal", Rol: RolUsuario.CoordinadorDePrograma),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000002"), Correo: "coord2@ascenso.org", Nombre: "Coordinadora Adjunta", Rol: RolUsuario.CoordinadorDePrograma),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000003"), Correo: "finanzas1@ascenso.org", Nombre: "Administrador Financiero 1", Rol: RolUsuario.AdministradorFinanciero),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000004"), Correo: "finanzas2@ascenso.org", Nombre: "Administradora Financiera 2", Rol: RolUsuario.AdministradorFinanciero),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000005"), Correo: "eval1@ascenso.org", Nombre: "Evaluador Comité 1", Rol: RolUsuario.Evaluador),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000006"), Correo: "eval2@ascenso.org", Nombre: "Evaluadora Comité 2", Rol: RolUsuario.Evaluador),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000007"), Correo: "eval3@ascenso.org", Nombre: "Evaluador Comité 3", Rol: RolUsuario.Evaluador),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000008"), Correo: "direccion@ascenso.org", Nombre: "Dirección Fundación Ascenso", Rol: RolUsuario.DireccionFundacion),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000009"), Correo: "postulante1@correo.com", Nombre: "Ana Sofía Pérez", Rol: RolUsuario.Postulante),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000010"), Correo: "postulante2@correo.com", Nombre: "Carlos Eduardo Rivas", Rol: RolUsuario.Postulante),
            (Id: Guid.Parse("50000000-0000-0000-0000-000000000011"), Correo: "postulante3@correo.com", Nombre: "María Valentina Rojas", Rol: RolUsuario.Postulante)
        };

        var existingEmails = await _dbContext.Usuarios
            .Select(u => u.Correo.ToLower())
            .ToListAsync(cancellationToken);
        var existingSet = existingEmails.ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var user in desiredUsers)
        {
            if (!existingSet.Contains(user.Correo))
            {
                var hash = _passwordHasher.Hash(DefaultSeedPassword);
                _dbContext.Usuarios.Add(UsuarioRef.Crear(
                    user.Id,
                    user.Correo,
                    hash,
                    user.Nombre,
                    user.Rol));
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
