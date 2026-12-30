using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ascenso.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeedCatalogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "donantes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_donantes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "periodos_academicos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: false),
                    es_actual = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_periodos_academicos", x => x.id);
                    table.CheckConstraint("ck_periodos_academicos_rango_fechas", "fecha_fin > fecha_inicio");
                });

            migrationBuilder.CreateTable(
                name: "universidades_aliadas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    convenio_activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_universidades_aliadas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    correo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    nombre_completo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    rol = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "carreras_elegibles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    universidad_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    matricula_referencia_periodo = table.Column<decimal>(type: "numeric(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_carreras_elegibles", x => x.id);
                    table.CheckConstraint("ck_carreras_elegibles_matricula_positiva", "matricula_referencia_periodo > 0");
                    table.ForeignKey(
                        name: "FK_carreras_elegibles_universidades_aliadas_universidad_id",
                        column: x => x.universidad_id,
                        principalTable: "universidades_aliadas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_carreras_elegibles_universidad_nombre",
                table: "carreras_elegibles",
                columns: new[] { "universidad_id", "nombre" });

            migrationBuilder.CreateIndex(
                name: "ux_periodos_academicos_codigo",
                table: "periodos_academicos",
                column: "codigo",
                unique: true);

            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX ux_usuarios_correo_lower ON usuarios (LOWER(correo));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DROP INDEX IF EXISTS ux_usuarios_correo_lower;");

            migrationBuilder.DropTable(
                name: "carreras_elegibles");

            migrationBuilder.DropTable(
                name: "donantes");

            migrationBuilder.DropTable(
                name: "periodos_academicos");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "universidades_aliadas");
        }
    }
}
