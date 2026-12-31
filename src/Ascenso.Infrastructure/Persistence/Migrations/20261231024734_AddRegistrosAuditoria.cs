using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ascenso.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrosAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "registros_auditoria",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    postulacion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    beca_id = table.Column<Guid>(type: "uuid", nullable: true),
                    estudiante_id = table.Column<Guid>(type: "uuid", nullable: false),
                    periodo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_decision = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    estado_anterior = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    estado_nuevo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    actor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    actor_etiqueta = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    fecha_hora_utc = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    justificacion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_registros_auditoria", x => x.id);
                    table.CheckConstraint("ck_registros_auditoria_actor_etiqueta_no_vacia", "LENGTH(TRIM(actor_etiqueta)) > 0");
                    table.CheckConstraint("ck_registros_auditoria_actor_tipo_nivel_a", "actor_tipo IN ('CoordinadorDePrograma', 'Postulante', 'SistemaVencimientoAutomatico')");
                    table.CheckConstraint("ck_registros_auditoria_estado_anterior_no_vacio", "LENGTH(TRIM(estado_anterior)) > 0");
                    table.CheckConstraint("ck_registros_auditoria_estado_nuevo_no_vacio", "LENGTH(TRIM(estado_nuevo)) > 0");
                    table.CheckConstraint("ck_registros_auditoria_justificacion_no_vacia", "LENGTH(TRIM(justificacion)) > 0");
                    table.CheckConstraint("ck_registros_auditoria_tipo_decision_nivel_a", "tipo_decision IN ('Otorgamiento', 'RechazoNoSeleccion', 'AceptacionOferta', 'RechazoOferta', 'VencimientoAutomatico')");
                    table.ForeignKey(
                        name: "FK_registros_auditoria_periodos_academicos_periodo_id",
                        column: x => x.periodo_id,
                        principalTable: "periodos_academicos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registros_auditoria_usuarios_actor_id",
                        column: x => x.actor_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_registros_auditoria_usuarios_estudiante_id",
                        column: x => x.estudiante_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_registros_auditoria_actor_id",
                table: "registros_auditoria",
                column: "actor_id");

            migrationBuilder.CreateIndex(
                name: "ix_registros_auditoria_beca_id",
                table: "registros_auditoria",
                column: "beca_id");

            migrationBuilder.CreateIndex(
                name: "IX_registros_auditoria_estudiante_id",
                table: "registros_auditoria",
                column: "estudiante_id");

            migrationBuilder.CreateIndex(
                name: "IX_registros_auditoria_periodo_id",
                table: "registros_auditoria",
                column: "periodo_id");

            migrationBuilder.CreateIndex(
                name: "ix_registros_auditoria_postulacion_fecha",
                table: "registros_auditoria",
                columns: new[] { "postulacion_id", "fecha_hora_utc", "id" });

            // Trigger append-only (RF-35-HU-3): bloquea estrictamente UPDATE y DELETE por fila con P0001,
            // sin bloquear TRUNCATE para preservar el reset dinámico de ascenso_test en pruebas de integración.
            migrationBuilder.Sql(
                """
                CREATE OR REPLACE FUNCTION fn_bloquear_mutacion_registros_auditoria()
                RETURNS trigger AS $$
                BEGIN
                    RAISE EXCEPTION 'AUDITORIA_INMUTABLE: Los registros de auditoria son append-only y no pueden modificarse ni eliminarse.'
                        USING ERRCODE = 'P0001';
                END;
                $$ LANGUAGE plpgsql;

                CREATE TRIGGER trg_registros_auditoria_append_only
                BEFORE UPDATE OR DELETE ON registros_auditoria
                FOR EACH ROW
                EXECUTE FUNCTION fn_bloquear_mutacion_registros_auditoria();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP TRIGGER IF EXISTS trg_registros_auditoria_append_only ON registros_auditoria;
                DROP FUNCTION IF EXISTS fn_bloquear_mutacion_registros_auditoria();
                """);

            migrationBuilder.DropTable(
                name: "registros_auditoria");
        }
    }
}
