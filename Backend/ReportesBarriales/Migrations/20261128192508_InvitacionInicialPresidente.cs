using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReportesBarriales.Migrations
{
    /// <inheritdoc />
    public partial class InvitacionInicialPresidente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "codigo_presidente",
                columns: new[] { "codigo_id", "codigo_unico", "fecha_expiracion" },
                values: new object[] { 1, "admin", new DateTime(2099, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "barrio_codigo_presidente",
                columns: new[] { "barrio_id", "codigo_id", "usuario_presidente_id" },
                values: new object[] { 1, 1, null });

            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('reportes_tarija_5nf.codigo_presidente', 'codigo_id'), GREATEST((SELECT MAX(codigo_id) FROM reportes_tarija_5nf.codigo_presidente) + 1, nextval(pg_get_serial_sequence('reportes_tarija_5nf.codigo_presidente', 'codigo_id'))), false);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "reportes_tarija_5nf",
                table: "barrio_codigo_presidente",
                keyColumns: new[] { "barrio_id", "codigo_id" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                schema: "reportes_tarija_5nf",
                table: "codigo_presidente",
                keyColumn: "codigo_id",
                keyValue: 1);
        }
    }
}
