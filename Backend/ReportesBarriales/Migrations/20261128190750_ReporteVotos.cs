using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReportesBarriales.Migrations
{
    /// <inheritdoc />
    public partial class ReporteVotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "reporte_voto",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    voto_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    reporte_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    fecha_eliminacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporte_voto", x => x.voto_id);
                    table.ForeignKey(
                        name: "FK_reporte_voto_reporte_reporte_id",
                        column: x => x.reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "reporte",
                        principalColumn: "reporte_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reporte_voto_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_reporte_voto_usuario_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_voto",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ux_reporte_voto_activo",
                schema: "reportes_tarija_5nf",
                table: "reporte_voto",
                columns: new[] { "reporte_id", "usuario_id" },
                unique: true,
                filter: "fecha_eliminacion IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reporte_voto",
                schema: "reportes_tarija_5nf");
        }
    }
}
