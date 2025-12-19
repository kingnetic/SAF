using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SAF.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSchemaAndAddEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "STB");

            migrationBuilder.RenameTable(
                name: "StbParametro",
                newName: "StbParametro",
                newSchema: "STB");

            migrationBuilder.RenameTable(
                name: "StbCatalogo",
                newName: "StbCatalogo",
                newSchema: "STB");

            migrationBuilder.CreateTable(
                name: "StbEstructuraOrganizativa",
                schema: "STB",
                columns: table => new
                {
                    StbEstructuraOrganizativaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CentroCosto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NombreCorto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NombreLargo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    ObjStbClasificDependenciaID = table.Column<int>(type: "int", nullable: true),
                    ObjStbTipoEstructuraOrgID = table.Column<int>(type: "int", nullable: true),
                    ObjStbEstructuraOrgPadreID = table.Column<int>(type: "int", nullable: true),
                    ObjAnio = table.Column<int>(type: "int", nullable: true),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StbEstructuraOrganizativa", x => x.StbEstructuraOrganizativaID);
                    table.ForeignKey(
                        name: "FK_StbEstructuraOrganizativa_StbEstructuraOrganizativa_ObjStbEstructuraOrgPadreID",
                        column: x => x.ObjStbEstructuraOrgPadreID,
                        principalSchema: "STB",
                        principalTable: "StbEstructuraOrganizativa",
                        principalColumn: "StbEstructuraOrganizativaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StbUbicacionGeografica",
                schema: "STB",
                columns: table => new
                {
                    StbUbicacionGeograficaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodigoINEC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Reservado = table.Column<bool>(type: "bit", nullable: true),
                    ObjStbTipoUbicGeoID = table.Column<int>(type: "int", nullable: false),
                    ObjStbUbicGeoPadreID = table.Column<int>(type: "int", nullable: true),
                    ParentUbicacionGeoId = table.Column<int>(type: "int", nullable: true),
                    ObjStbDistritoID = table.Column<int>(type: "int", nullable: true),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StbUbicacionGeografica", x => x.StbUbicacionGeograficaID);
                    table.ForeignKey(
                        name: "FK_StbUbicacionGeografica_StbUbicacionGeografica_ObjStbUbicGeoPadreID",
                        column: x => x.ObjStbUbicGeoPadreID,
                        principalSchema: "STB",
                        principalTable: "StbUbicacionGeografica",
                        principalColumn: "StbUbicacionGeograficaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StbEstructuraOrganizativa_ObjStbEstructuraOrgPadreID",
                schema: "STB",
                table: "StbEstructuraOrganizativa",
                column: "ObjStbEstructuraOrgPadreID");

            migrationBuilder.CreateIndex(
                name: "IX_StbUbicacionGeografica_ObjStbUbicGeoPadreID",
                schema: "STB",
                table: "StbUbicacionGeografica",
                column: "ObjStbUbicGeoPadreID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StbEstructuraOrganizativa",
                schema: "STB");

            migrationBuilder.DropTable(
                name: "StbUbicacionGeografica",
                schema: "STB");

            migrationBuilder.RenameTable(
                name: "StbParametro",
                schema: "STB",
                newName: "StbParametro");

            migrationBuilder.RenameTable(
                name: "StbCatalogo",
                schema: "STB",
                newName: "StbCatalogo");
        }
    }
}
