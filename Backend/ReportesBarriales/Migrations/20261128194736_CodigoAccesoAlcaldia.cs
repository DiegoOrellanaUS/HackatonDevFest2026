using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ReportesBarriales.Migrations
{
    /// <inheritdoc />
    public partial class CodigoAccesoAlcaldia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "codigo_acceso",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    codigo_acceso_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo_unico = table.Column<string>(type: "varchar(50)", nullable: false),
                    rol_id = table.Column<int>(type: "integer", nullable: false),
                    usado = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "FALSE"),
                    fecha_expiracion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_codigo_acceso", x => x.codigo_acceso_id);
                    table.ForeignKey(
                        name: "FK_codigo_acceso_rol_rol_id",
                        column: x => x.rol_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "rol",
                        principalColumn: "rol_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_codigo_acceso_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "codigo_acceso",
                columns: new[] { "codigo_acceso_id", "codigo_unico", "fecha_expiracion", "rol_id", "usuario_id" },
                values: new object[] { 1, "alcaldia", new DateTime(2099, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), 4, null });

            migrationBuilder.CreateIndex(
                name: "IX_codigo_acceso_codigo_unico",
                schema: "reportes_tarija_5nf",
                table: "codigo_acceso",
                column: "codigo_unico",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_codigo_acceso_rol_id",
                schema: "reportes_tarija_5nf",
                table: "codigo_acceso",
                column: "rol_id");

            migrationBuilder.CreateIndex(
                name: "IX_codigo_acceso_usuario_id",
                schema: "reportes_tarija_5nf",
                table: "codigo_acceso",
                column: "usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "codigo_acceso",
                schema: "reportes_tarija_5nf");
        }
    }
}
