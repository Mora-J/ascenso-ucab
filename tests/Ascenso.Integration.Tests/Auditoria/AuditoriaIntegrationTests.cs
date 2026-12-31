using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Ascenso.Application.Abstractions;
using Ascenso.Application.Auditoria;
using Ascenso.Application.Behaviors;
using Ascenso.Domain.Auditoria;
using Ascenso.Domain.Common;
using Ascenso.Domain.Enums;
using Ascenso.Domain.Repositories;
using Ascenso.Domain.ValueObjects;
using Ascenso.Infrastructure.Persistence;
using Ascenso.Integration.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Ascenso.Integration.Tests.Auditoria;

/// <summary>
/// Pruebas de integración y seguridad para RF-35 contra ascenso_test (CP-I-11 y cobertura RBAC CP-I-08).
/// Comparte la instancia única de AscensoApiFactory vía IntegrationCollection.
/// </summary>
[Collection(AscensoApiFactory.CollectionName)]
public sealed class AuditoriaIntegrationTests : IAsyncLifetime
{
    private static readonly Guid Periodo20262Id = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid Coord1Id = Guid.Parse("50000000-0000-0000-0000-000000000001");
    private static readonly Guid Postulante1Id = Guid.Parse("50000000-0000-0000-0000-000000000009");

    private readonly AscensoApiFactory _factory;

    public AuditoriaIntegrationTests(AscensoApiFactory factory)
    {
        _factory = factory;
    }

    public Task InitializeAsync() => _factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CP_I_11_a_Rollback_Atomico_En_PostgreSQL_Cuando_Falla_Persistencia_De_Auditoria()
    {
        var postulacionId = Guid.NewGuid();
        var becaId = Guid.NewGuid();
        var registroValidoPrevio = RegistroAuditoria.Crear(
            postulacionId,
            becaId,
            Postulante1Id,
            Periodo20262Id,
            TipoDecisionAuditoria.Otorgamiento,
            "EnEvaluacion",
            "Otorgada",
            Coord1Id,
            TipoActorAuditoria.CoordinadorDePrograma,
            "Coordinador Principal",
            new DateTimeOffset(2026, 12, 30, 18, 0, 0, TimeSpan.Zero),
            JustificacionDecision.Crear("Otorgamiento inicial dentro de la transacción."));

        // Registro que fallará en PostgreSQL por FK inexistente en estudiante_id, simulando un fallo
        // de persistencia de auditoría dentro de la misma transacción TransactionBehavior / IUnitOfWork.
        var registroAuditoriaConFalloFk = RegistroAuditoria.Crear(
            postulacionId,
            becaId,
            estudianteId: Guid.NewGuid(),
            Periodo20262Id,
            TipoDecisionAuditoria.AceptacionOferta,
            "Otorgada",
            "Activa",
            Postulante1Id,
            TipoActorAuditoria.Postulante,
            "Ana Sofía Pérez",
            new DateTimeOffset(2026, 12, 30, 19, 0, 0, TimeSpan.Zero),
            JustificacionDecision.AceptacionEstandar);

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var postCommit = scope.ServiceProvider.GetRequiredService<IPostCommitTaskQueue>();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var repo = scope.ServiceProvider.GetRequiredService<IRegistroAuditoriaRepository>();

            var behavior = new TransactionBehavior<FakeAuditCommand, bool>(uow, postCommit);
            var postCommitExecuted = false;

            await Assert.ThrowsAsync<DbUpdateException>(() =>
                behavior.Handle(
                    new FakeAuditCommand(),
                    async () =>
                    {
                        // Primera escritura enviada a la transacción abierta en PostgreSQL
                        await repo.AddAsync(registroValidoPrevio);
                        await dbContext.SaveChangesAsync();

                        // Efecto post-commit encolado: no debe ejecutarse si la transacción revierte
                        postCommit.Enqueue(_ =>
                        {
                            postCommitExecuted = true;
                            return Task.CompletedTask;
                        });

                        // Falla la persistencia del evento de auditoría dentro de la misma transacción
                        await repo.AddAsync(registroAuditoriaConFalloFk);
                        return true;
                    },
                    CancellationToken.None));

            Assert.False(postCommitExecuted);
        }

        // En un scope limpio: 0 registros persistidos -> rollback completo en PostgreSQL
        await using (var verifyScope = _factory.Services.CreateAsyncScope())
        {
            var verifyRepo = verifyScope.ServiceProvider.GetRequiredService<IRegistroAuditoriaRepository>();
            var persisted = await verifyRepo.GetByPostulacionIdAsync(postulacionId);
            Assert.Empty(persisted);
        }
    }

    [Fact]
    public async Task CP_I_11_b_Trigger_AppendOnly_Bloquea_Update_Y_Delete_SQL_Y_Permite_Truncate_En_AscensoTest()
    {
        var postulacionId = Guid.NewGuid();
        var registro = RegistroAuditoria.Crear(
            postulacionId,
            Guid.NewGuid(),
            Postulante1Id,
            Periodo20262Id,
            TipoDecisionAuditoria.Otorgamiento,
            "EnEvaluacion",
            "Otorgada",
            Coord1Id,
            TipoActorAuditoria.CoordinadorDePrograma,
            "Coordinador Principal",
            new DateTimeOffset(2026, 12, 30, 20, 0, 0, TimeSpan.Zero),
            JustificacionDecision.Crear("Justificación original inmutable."));

        await PersistirRegistrosAsync(registro);

        await using var conn = new NpgsqlConnection(_factory.TestConnectionString);
        await conn.OpenAsync();

        // 1. UPDATE directo en SQL debe ser rechazado por el trigger con ERRCODE P0001
        await using (var updateCmd = new NpgsqlCommand(
            "UPDATE registros_auditoria SET justificacion = 'Alterado' WHERE id = @id;", conn))
        {
            updateCmd.Parameters.AddWithValue("id", registro.Id);
            var updateEx = await Assert.ThrowsAsync<PostgresException>(() => updateCmd.ExecuteNonQueryAsync());
            Assert.Equal("P0001", updateEx.SqlState);
            Assert.Contains(ErrorCodes.AuditoriaInmutable, updateEx.MessageText, StringComparison.Ordinal);
        }

        // 2. DELETE directo en SQL debe ser rechazado por el trigger con ERRCODE P0001
        await using (var deleteCmd = new NpgsqlCommand(
            "DELETE FROM registros_auditoria WHERE id = @id;", conn))
        {
            deleteCmd.Parameters.AddWithValue("id", registro.Id);
            var deleteEx = await Assert.ThrowsAsync<PostgresException>(() => deleteCmd.ExecuteNonQueryAsync());
            Assert.Equal("P0001", deleteEx.SqlState);
            Assert.Contains(ErrorCodes.AuditoriaInmutable, deleteEx.MessageText, StringComparison.Ordinal);
        }

        // 3. Verificar que el registro original permanece completamente intacto
        await using (var verifyScope = _factory.Services.CreateAsyncScope())
        {
            var repo = verifyScope.ServiceProvider.GetRequiredService<IRegistroAuditoriaRepository>();
            var items = await repo.GetByPostulacionIdAsync(postulacionId);
            Assert.Single(items);
            Assert.Equal("Justificación original inmutable.", items[0].Justificacion.Texto);
        }

        // 4. Verificar que ResetDatabaseAsync (TRUNCATE ... RESTART IDENTITY CASCADE) sigue operando en ascenso_test
        await _factory.ResetDatabaseAsync();

        await using (var afterResetScope = _factory.Services.CreateAsyncScope())
        {
            var dbContext = afterResetScope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal(0, await dbContext.RegistrosAuditoria.CountAsync());
            Assert.Equal(11, await dbContext.Usuarios.CountAsync());
        }
    }

    [Fact]
    public async Task CP_I_11_b_Http_Rechaza_Put_Patch_Delete_Y_Post_Sobre_Auditoria()
    {
        var postulacionId = Guid.NewGuid();
        var registro = RegistroAuditoria.Crear(
            postulacionId,
            null,
            Postulante1Id,
            Periodo20262Id,
            TipoDecisionAuditoria.RechazoNoSeleccion,
            "EnEvaluacion",
            "Rechazada",
            Coord1Id,
            TipoActorAuditoria.CoordinadorDePrograma,
            "Coordinador Principal",
            new DateTimeOffset(2026, 12, 30, 20, 30, 0, TimeSpan.Zero),
            JustificacionDecision.Crear("Fuera de línea de corte."));

        await PersistirRegistrosAsync(registro);

        var direccionClient = await _factory.CreateAuthenticatedClientAsync("direccion@ascenso.org");
        var url = $"/api/v1/postulaciones/{postulacionId}/auditoria";

        using var putResp = await direccionClient.PutAsync(
            url,
            new StringContent("{}", Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.MethodNotAllowed, putResp.StatusCode);

        using var patchReq = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };
        using var patchResp = await direccionClient.SendAsync(patchReq);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, patchResp.StatusCode);

        using var deleteResp = await direccionClient.DeleteAsync(url);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, deleteResp.StatusCode);

        using var postResp = await direccionClient.PostAsync(
            url,
            new StringContent("{}", Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.MethodNotAllowed, postResp.StatusCode);

        // El registro sigue intacto al consultarlo por GET
        var historial = await direccionClient.GetFromJsonAsync<HistorialAuditoriaDto>(url);
        Assert.NotNull(historial);
        Assert.Single(historial.Registros);
        Assert.Equal("Fuera de línea de corte.", historial.Registros[0].Justificacion);
    }

    [Fact]
    public async Task CP_I_08_Y_CP_I_11_c_Rbac_Jwt_Orden_Cronologico_Estado_Vacio_Y_Validacion_400()
    {
        var postulacionConEventos = Guid.NewGuid();
        var postulacionSinEventos = Guid.NewGuid();
        var becaId = Guid.NewGuid();

        var t1 = new DateTimeOffset(2026, 12, 28, 14, 0, 0, TimeSpan.Zero);
        var t2 = new DateTimeOffset(2026, 12, 29, 16, 30, 0, TimeSpan.Zero);
        var t3 = new DateTimeOffset(2026, 12, 30, 18, 45, 0, TimeSpan.Zero);

        var r1 = RegistroAuditoria.Crear(
            postulacionConEventos,
            becaId,
            Postulante1Id,
            Periodo20262Id,
            TipoDecisionAuditoria.Otorgamiento,
            "EnEvaluacion",
            "Otorgada",
            Coord1Id,
            TipoActorAuditoria.CoordinadorDePrograma,
            "Coordinador Principal",
            t1,
            JustificacionDecision.Crear("Otorgada por desempeño sobresaliente."));

        var r2 = RegistroAuditoria.Crear(
            postulacionConEventos,
            becaId,
            Postulante1Id,
            Periodo20262Id,
            TipoDecisionAuditoria.AceptacionOferta,
            "Otorgada",
            "Activa",
            Postulante1Id,
            TipoActorAuditoria.Postulante,
            "Ana Sofía Pérez",
            t2,
            JustificacionDecision.AceptacionEstandar);

        var r3 = RegistroAuditoria.Crear(
            postulacionConEventos,
            becaId,
            Postulante1Id,
            Periodo20262Id,
            TipoDecisionAuditoria.VencimientoAutomatico,
            "Otorgada",
            "Rechazada",
            null,
            TipoActorAuditoria.SistemaVencimientoAutomatico,
            RegistroAuditoria.EtiquetaSistemaVencimientoAutomatico,
            t3,
            JustificacionDecision.VencimientoAutomaticoEstandar);

        // Insertar fuera de orden temporal para verificar ordenamiento SQL ascendente por fecha_hora_utc
        await PersistirRegistrosAsync(r3, r1, r2);

        // 1. Sin token JWT -> 401 Unauthorized (application/problem+json)
        var anonymousClient = _factory.CreateClient();
        var unauthResp = await anonymousClient.GetAsync($"/api/v1/postulaciones/{postulacionConEventos}/auditoria");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthResp.StatusCode);
        Assert.Equal("application/problem+json", unauthResp.Content.Headers.ContentType?.MediaType);
        using (var doc = JsonDocument.Parse(await unauthResp.Content.ReadAsStringAsync()))
        {
            Assert.Equal(ErrorCodes.CredencialesInvalidas, doc.RootElement.GetProperty("code").GetString());
        }

        // 2. Roles no autorizados (Postulante, Evaluador, AdministradorFinanciero) -> 403 Forbidden
        foreach (var forbiddenEmail in new[] { "postulante1@correo.com", "eval1@ascenso.org", "finanzas1@ascenso.org" })
        {
            var forbiddenClient = await _factory.CreateAuthenticatedClientAsync(forbiddenEmail);
            var forbiddenResp = await forbiddenClient.GetAsync($"/api/v1/postulaciones/{postulacionConEventos}/auditoria");
            Assert.Equal(HttpStatusCode.Forbidden, forbiddenResp.StatusCode);
            Assert.Equal("application/problem+json", forbiddenResp.Content.Headers.ContentType?.MediaType);
            using var doc = JsonDocument.Parse(await forbiddenResp.Content.ReadAsStringAsync());
            Assert.Equal(ErrorCodes.AccesoDenegado, doc.RootElement.GetProperty("code").GetString());
        }

        // 3. Dirección de la Fundación -> 200 OK con orden cronológico exacto [t1, t2, t3]
        var direccionClient = await _factory.CreateAuthenticatedClientAsync("direccion@ascenso.org");
        var historialDireccion = await direccionClient.GetFromJsonAsync<HistorialAuditoriaDto>(
            $"/api/v1/postulaciones/{postulacionConEventos}/auditoria");

        Assert.NotNull(historialDireccion);
        Assert.Equal(postulacionConEventos, historialDireccion.PostulacionId);
        Assert.True(historialDireccion.Inmutable);
        Assert.Equal(3, historialDireccion.Registros.Count);
        Assert.Equal("Otorgamiento", historialDireccion.Registros[0].TipoDecision);
        Assert.Equal("CoordinadorDePrograma", historialDireccion.Registros[0].ActorTipo);
        Assert.Equal("AceptacionOferta", historialDireccion.Registros[1].TipoDecision);
        Assert.Equal("Postulante", historialDireccion.Registros[1].ActorTipo);
        Assert.Equal("VencimientoAutomatico", historialDireccion.Registros[2].TipoDecision);
        Assert.Equal("SistemaVencimientoAutomatico", historialDireccion.Registros[2].ActorTipo);
        Assert.Null(historialDireccion.Registros[2].ActorId);
        Assert.Equal(RegistroAuditoria.EtiquetaSistemaVencimientoAutomatico, historialDireccion.Registros[2].ActorEtiqueta);

        // 4. Coordinador de Programa -> 200 OK con los mismos eventos
        var coordClient = await _factory.CreateAuthenticatedClientAsync("coord1@ascenso.org");
        var historialCoord = await coordClient.GetFromJsonAsync<HistorialAuditoriaDto>(
            $"/api/v1/postulaciones/{postulacionConEventos}/auditoria");
        Assert.NotNull(historialCoord);
        Assert.Equal(3, historialCoord.Registros.Count);

        // 5. Postulación sin decisiones -> 200 OK con lista vacía controlada (RF-35-HU-2 Escenario 2)
        var historialVacio = await direccionClient.GetFromJsonAsync<HistorialAuditoriaDto>(
            $"/api/v1/postulaciones/{postulacionSinEventos}/auditoria");
        Assert.NotNull(historialVacio);
        Assert.Equal(postulacionSinEventos, historialVacio.PostulacionId);
        Assert.True(historialVacio.Inmutable);
        Assert.Empty(historialVacio.Registros);

        // 6. UUID malformado -> 400 Bad Request (application/problem+json, code = VALIDACION_ENTRADA)
        var badUuidResp = await direccionClient.GetAsync("/api/v1/postulaciones/no-es-un-uuid/auditoria");
        Assert.Equal(HttpStatusCode.BadRequest, badUuidResp.StatusCode);
        Assert.Equal("application/problem+json", badUuidResp.Content.Headers.ContentType?.MediaType);
        using (var doc = JsonDocument.Parse(await badUuidResp.Content.ReadAsStringAsync()))
        {
            Assert.Equal(ErrorCodes.ValidacionEntrada, doc.RootElement.GetProperty("code").GetString());
            Assert.True(doc.RootElement.TryGetProperty("errors", out _));
        }

        // 7. Guid.Empty -> 400 Bad Request (application/problem+json, code = VALIDACION_ENTRADA)
        var emptyUuidResp = await coordClient.GetAsync($"/api/v1/postulaciones/{Guid.Empty}/auditoria");
        Assert.Equal(HttpStatusCode.BadRequest, emptyUuidResp.StatusCode);
        Assert.Equal("application/problem+json", emptyUuidResp.Content.Headers.ContentType?.MediaType);
        using (var doc = JsonDocument.Parse(await emptyUuidResp.Content.ReadAsStringAsync()))
        {
            Assert.Equal(ErrorCodes.ValidacionEntrada, doc.RootElement.GetProperty("code").GetString());
            Assert.True(doc.RootElement.GetProperty("errors").TryGetProperty("postulacionId", out _));
        }
    }

    private async Task PersistirRegistrosAsync(params RegistroAuditoria[] registros)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var repo = scope.ServiceProvider.GetRequiredService<IRegistroAuditoriaRepository>();

        await uow.BeginTransactionAsync();
        foreach (var registro in registros)
        {
            await repo.AddAsync(registro);
        }

        await uow.CommitAsync();
    }

    private sealed record FakeAuditCommand : ICommand<bool>;
}
