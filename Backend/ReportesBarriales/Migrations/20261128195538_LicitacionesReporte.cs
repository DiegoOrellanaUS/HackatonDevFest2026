using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReportesBarriales.Migrations
{
    /// <inheritdoc />
    public partial class LicitacionesReporte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "licitacion",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    licitacion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    reporte_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false),
                    presupuesto = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    cv_archivo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    fecha_decision = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_licitacion", x => x.licitacion_id);
                    table.ForeignKey(
                        name: "FK_licitacion_reporte_reporte_id",
                        column: x => x.reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "reporte",
                        principalColumn: "reporte_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_licitacion_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_licitacion_reporte_id",
                schema: "reportes_tarija_5nf",
                table: "licitacion",
                column: "reporte_id",
                unique: true,
                filter: "estado = 'APROBADA'");

            migrationBuilder.CreateIndex(
                name: "IX_licitacion_reporte_id_usuario_id",
                schema: "reportes_tarija_5nf",
                table: "licitacion",
                columns: new[] { "reporte_id", "usuario_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_licitacion_usuario_id",
                schema: "reportes_tarija_5nf",
                table: "licitacion",
                column: "usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "licitacion",
                schema: "reportes_tarija_5nf");
        }
    }
}
