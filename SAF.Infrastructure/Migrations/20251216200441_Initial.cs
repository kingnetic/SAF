using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAF.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StbCatalogo",
                columns: table => new
                {
                    StbCatalogoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nivel = table.Column<byte>(type: "tinyint", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Reservado = table.Column<bool>(type: "bit", nullable: false),
                    ObjStbCatalogoPadreID = table.Column<int>(type: "int", nullable: true),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StbCatalogo", x => x.StbCatalogoID);
                    table.ForeignKey(
                        name: "FK_StbCatalogo_StbCatalogo_ObjStbCatalogoPadreID",
                        column: x => x.ObjStbCatalogoPadreID,
                        principalTable: "StbCatalogo",
                        principalColumn: "StbCatalogoID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StbParametro",
                columns: table => new
                {
                    StbParametroID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValorMin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValorMax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ColorValorMin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ColorValorMax = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nivel = table.Column<byte>(type: "tinyint", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Reservado = table.Column<bool>(type: "bit", nullable: true),
                    ObjStbParametroPadreID = table.Column<int>(type: "int", nullable: true),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StbParametro", x => x.StbParametroID);
                    table.ForeignKey(
                        name: "FK_StbParametro_StbParametro_ObjStbParametroPadreID",
                        column: x => x.ObjStbParametroPadreID,
                        principalTable: "StbParametro",
                        principalColumn: "StbParametroID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StbCatalogo_ObjStbCatalogoPadreID",
                table: "StbCatalogo",
                column: "ObjStbCatalogoPadreID");

            migrationBuilder.CreateIndex(
                name: "IX_StbParametro_ObjStbParametroPadreID",
                table: "StbParametro",
                column: "ObjStbParametroPadreID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StbCatalogo");

            migrationBuilder.DropTable(
                name: "StbParametro");
        }
    }
}
