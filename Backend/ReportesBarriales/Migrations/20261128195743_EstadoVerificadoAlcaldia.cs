using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReportesBarriales.Migrations
{
    /// <inheritdoc />
    public partial class EstadoVerificadoAlcaldia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "estado_reporte",
                columns: new[] { "estado_reporte_id", "color_hex", "nombre" },
                values: new object[] { 7, "#0F766E", "VERIFICADO_ALCALDIA" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "reportes_tarija_5nf",
                table: "estado_reporte",
                keyColumn: "estado_reporte_id",
                keyValue: 7);
        }
    }
}
