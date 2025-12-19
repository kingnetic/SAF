using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SAF.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedStbCatalogo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "STB",
                table: "StbCatalogo",
                columns: new[] { "StbCatalogoID", "Activo", "Codigo", "Color", "Descripcion", "FechaCreacion", "FechaModificacion", "Nivel", "Nombre", "ObjStbCatalogoPadreID", "Reservado", "UsuarioCreacion", "UsuarioModificacion" },
                values: new object[,]
                {
                    { 1, true, "EstadoCivil", "#0084ff", "Estado Civil de la Persona", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, (byte)0, "Estado Civil", null, true, "SEED", null },
                    { 2, true, "01", "#000000", "Soltero(a)", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, (byte)1, "Soltero(a)", 1, true, "SEED", null },
                    { 3, true, "02", null, "Casado(a)", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, (byte)1, "Casado(a)", 1, true, "SEED", null },
                    { 4, true, "03", null, "Divorciado(a)", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, (byte)1, "Divorciado(a)", 1, true, "SEED", null },
                    { 5, true, "04", null, "Viudo(a)", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, (byte)1, "Viudo(a)", 1, true, "SEED", null },
                    { 7, true, "05", null, "Unión de Hecho Estable", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, (byte)1, "Unión de Hecho Estable", 1, true, "SEED", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbCatalogo",
                keyColumn: "StbCatalogoID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbCatalogo",
                keyColumn: "StbCatalogoID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbCatalogo",
                keyColumn: "StbCatalogoID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbCatalogo",
                keyColumn: "StbCatalogoID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbCatalogo",
                keyColumn: "StbCatalogoID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "STB",
                table: "StbCatalogo",
                keyColumn: "StbCatalogoID",
                keyValue: 1);
        }
    }
}
