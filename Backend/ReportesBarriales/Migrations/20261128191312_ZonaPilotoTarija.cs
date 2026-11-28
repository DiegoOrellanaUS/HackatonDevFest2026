using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReportesBarriales.Migrations
{
    /// <inheritdoc />
    public partial class ZonaPilotoTarija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "barrio",
                columns: new[] { "barrio_id", "nombre", "poligono_geojson" },
                values: new object[] { 1, "Área piloto de Tarija", null });

            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "distrito",
                columns: new[] { "distrito_id", "nombre" },
                values: new object[] { 1, "Distrito urbano de Tarija" });

            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "distrito_barrio",
                columns: new[] { "barrio_id", "distrito_id" },
                values: new object[] { 1, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "reportes_tarija_5nf",
                table: "distrito_barrio",
                keyColumns: new[] { "barrio_id", "distrito_id" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                schema: "reportes_tarija_5nf",
                table: "barrio",
                keyColumn: "barrio_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "reportes_tarija_5nf",
                table: "distrito",
                keyColumn: "distrito_id",
                keyValue: 1);
        }
    }
}
