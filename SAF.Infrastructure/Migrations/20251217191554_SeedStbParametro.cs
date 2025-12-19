using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SAF.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedStbParametro : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "STB",
                table: "StbParametro",
                columns: new[] { "StbParametroID", "Activo", "Codigo", "ColorValorMax", "ColorValorMin", "Descripcion", "FechaCreacion", "FechaModificacion", "Nivel", "Nombre", "ObjStbParametroPadreID", "Reservado", "UsuarioCreacion", "UsuarioModificacion", "ValorMax", "ValorMin" },
                values: new object[,]
                {
                    { 1, true, "UbicacionGeografica", "#ffc5d9", "#b3ecec", "Parámetros de la ubicación geográfica", new DateTime(2024, 9, 23, 8, 54, 47, 670, DateTimeKind.Utc), null, (byte)0, "Ubicación Geográfica", null, true, "mgonzalez", null, null, null },
                    { 4, true, "Reportes", "#ffc5d9", "#b3ecec", "Parámetros de Reportes", new DateTime(2024, 12, 23, 9, 31, 21, 967, DateTimeKind.Utc), null, (byte)0, "Reportes", null, null, "mgonzalez", null, null, null },
                    { 2, true, "001", "#ffc5d9", "#b3ecec", "Especifica los tipos de ubicación geográfica", new DateTime(2024, 9, 23, 8, 55, 18, 17, DateTimeKind.Utc), null, (byte)1, "FiltrarxTipoUGeo", 1, true, "mgonzalez", null, null, "Pais,Departamento,Municipio" },
                    { 3, true, "002", "#ffc5d9", "#b3ecec", "Especifica el último nivel de la ubicación geográfica", new DateTime(2024, 9, 23, 8, 56, 14, 107, DateTimeKind.Utc), null, (byte)1, "UltimoNivelUGeo", 1, true, "mgonzalez", null, "3", "1" },
                    { 5, true, "001", "#ffc5d9", "#b3ecec", "Encabezado general de los reportes", new DateTime(2024, 12, 23, 9, 34, 48, 650, DateTimeKind.Utc), null, (byte)1, "Header", 4, null, "mgonzalez", null, "INVUR", "Instituto de la Vivienda Urbana y Rural" },
                    { 6, true, "002", "#ffc5d9", "#b3ecec", "Ruta del logo del gobierno", new DateTime(2024, 12, 23, 9, 43, 32, 913, DateTimeKind.Utc), null, (byte)1, "LogoGobierno", 4, null, "mgonzalez", null, null, null },
                    { 7, true, "003", "#ffc5d9", "#b3ecec", "Ruta del logo del INVUR", new DateTime(2024, 12, 23, 9, 44, 6, 560, DateTimeKind.Utc), null, (byte)1, "LogoINVUR", 4, null, "mgonzalez", null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbParametro",
                keyColumn: "StbParametroID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbParametro",
                keyColumn: "StbParametroID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbParametro",
                keyColumn: "StbParametroID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbParametro",
                keyColumn: "StbParametroID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbParametro",
                keyColumn: "StbParametroID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbParametro",
                keyColumn: "StbParametroID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbParametro",
                keyColumn: "StbParametroID",
                keyValue: 4);
        }
    }
}
