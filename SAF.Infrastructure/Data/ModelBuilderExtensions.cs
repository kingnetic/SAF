using Microsoft.EntityFrameworkCore;
using SAF.Domain.STB;

namespace SAF.Infrastructure.Data;

public static class ModelBuilderExtensions
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        // Seeding StbCatalogo
        modelBuilder.Entity<StbCatalogo>().ToTable("StbCatalogo", "STB").HasData(
            new StbCatalogo
            {
                StbCatalogoID = 1,
                Codigo = "EstadoCivil",
                Nombre = "Estado Civil",
                Descripcion = "Estado Civil de la Persona",
                Nivel = 0,
                Activo = true,
                Reservado = true,
                ObjStbCatalogoPadreID = null,
                Color = "#0084ff",
                UsuarioCreacion = "SEED",
                FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new StbCatalogo
            {
                StbCatalogoID = 2,
                Codigo = "01",
                Nombre = "Soltero(a)",
                Descripcion = "Soltero(a)",
                Nivel = 1,
                Activo = true,
                Reservado = true,
                ObjStbCatalogoPadreID = 1,
                Color = "#000000",
                UsuarioCreacion = "SEED",
                FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new StbCatalogo
            {
                StbCatalogoID = 3,
                Codigo = "02",
                Nombre = "Casado(a)",
                Descripcion = "Casado(a)",
                Nivel = 1,
                Activo = true,
                Reservado = true,
                ObjStbCatalogoPadreID = 1,
                UsuarioCreacion = "SEED",
                FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new StbCatalogo
            {
                StbCatalogoID = 4,
                Codigo = "03",
                Nombre = "Divorciado(a)",
                Descripcion = "Divorciado(a)",
                Nivel = 1,
                Activo = true,
                Reservado = true,
                ObjStbCatalogoPadreID = 1,
                UsuarioCreacion = "SEED",
                FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new StbCatalogo
            {
                StbCatalogoID = 5,
                Codigo = "04",
                Nombre = "Viudo(a)",
                Descripcion = "Viudo(a)",
                Nivel = 1,
                Activo = true,
                Reservado = true,
                ObjStbCatalogoPadreID = 1,
                UsuarioCreacion = "SEED",
                FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new StbCatalogo
            {
                StbCatalogoID = 7,
                Codigo = "05",
                Nombre = "Unión de Hecho Estable",
                Descripcion = "Unión de Hecho Estable",
                Nivel = 1,
                Activo = true,
                Reservado = true,
                ObjStbCatalogoPadreID = 1,
                UsuarioCreacion = "SEED",
                FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seeding StbParametro
        modelBuilder.Entity<StbParametro>().ToTable("StbParametro", "STB").HasData(
            new StbParametro
            {
                StbParametroID = 1,
                Codigo = "UbicacionGeografica",
                Nombre = "Ubicación Geográfica",
                Descripcion = "Parámetros de la ubicación geográfica",
                ValorMin = null,
                ValorMax = null,
                ColorValorMin = "#b3ecec",
                ColorValorMax = "#ffc5d9",
                Nivel = 0,
                Activo = true,
                Reservado = true,
                ObjStbParametroPadreID = null,
                UsuarioCreacion = "mgonzalez",
                FechaCreacion = new DateTime(2024, 9, 23, 8, 54, 47, 670, DateTimeKind.Utc)
            },
            new StbParametro
            {
                StbParametroID = 2,
                Codigo = "001",
                Nombre = "FiltrarxTipoUGeo",
                Descripcion = "Especifica los tipos de ubicación geográfica",
                ValorMin = "Pais,Departamento,Municipio",
                ValorMax = null,
                ColorValorMin = "#b3ecec",
                ColorValorMax = "#ffc5d9",
                Nivel = 1,
                Activo = true,
                Reservado = true,
                ObjStbParametroPadreID = 1,
                UsuarioCreacion = "mgonzalez",
                FechaCreacion = new DateTime(2024, 9, 23, 8, 55, 18, 17, DateTimeKind.Utc)
            },
            new StbParametro
            {
                StbParametroID = 3,
                Codigo = "002",
                Nombre = "UltimoNivelUGeo",
                Descripcion = "Especifica el último nivel de la ubicación geográfica",
                ValorMin = "1",
                ValorMax = "3",
                ColorValorMin = "#b3ecec",
                ColorValorMax = "#ffc5d9",
                Nivel = 1,
                Activo = true,
                Reservado = true,
                ObjStbParametroPadreID = 1,
                UsuarioCreacion = "mgonzalez",
                FechaCreacion = new DateTime(2024, 9, 23, 8, 56, 14, 107, DateTimeKind.Utc)
            },
            new StbParametro
            {
                StbParametroID = 4,
                Codigo = "Reportes",
                Nombre = "Reportes",
                Descripcion = "Parámetros de Reportes",
                ValorMin = null,
                ValorMax = null,
                ColorValorMin = "#b3ecec",
                ColorValorMax = "#ffc5d9",
                Nivel = 0,
                Activo = true,
                Reservado = null,
                ObjStbParametroPadreID = null,
                UsuarioCreacion = "mgonzalez",
                FechaCreacion = new DateTime(2024, 12, 23, 9, 31, 21, 967, DateTimeKind.Utc)
            },
            new StbParametro
            {
                StbParametroID = 5,
                Codigo = "001",
                Nombre = "Header",
                Descripcion = "Encabezado general de los reportes",
                ValorMin = "Instituto de la Vivienda Urbana y Rural",
                ValorMax = "INVUR",
                ColorValorMin = "#b3ecec",
                ColorValorMax = "#ffc5d9",
                Nivel = 1,
                Activo = true,
                Reservado = null,
                ObjStbParametroPadreID = 4,
                UsuarioCreacion = "mgonzalez",
                FechaCreacion = new DateTime(2024, 12, 23, 9, 34, 48, 650, DateTimeKind.Utc)
            },
            new StbParametro
            {
                StbParametroID = 6,
                Codigo = "002",
                Nombre = "LogoGobierno",
                Descripcion = "Ruta del logo del gobierno",
                ValorMin = null,
                ValorMax = null,
                ColorValorMin = "#b3ecec",
                ColorValorMax = "#ffc5d9",
                Nivel = 1,
                Activo = true,
                Reservado = null,
                ObjStbParametroPadreID = 4,
                UsuarioCreacion = "mgonzalez",
                FechaCreacion = new DateTime(2024, 12, 23, 9, 43, 32, 913, DateTimeKind.Utc)
            },
            new StbParametro
            {
                StbParametroID = 7,
                Codigo = "003",
                Nombre = "LogoINVUR",
                Descripcion = "Ruta del logo del INVUR",
                ValorMin = null,
                ValorMax = null,
                ColorValorMin = "#b3ecec",
                ColorValorMax = "#ffc5d9",
                Nivel = 1,
                Activo = true,
                Reservado = null,
                ObjStbParametroPadreID = 4,
                UsuarioCreacion = "mgonzalez",
                FechaCreacion = new DateTime(2024, 12, 23, 9, 44, 6, 560, DateTimeKind.Utc)
            }
        );
    }
}
