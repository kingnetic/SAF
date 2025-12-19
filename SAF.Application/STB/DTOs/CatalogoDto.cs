namespace SAF.Application.STB.DTOs;

public record CatalogoDto(
    int StbCatalogoID,
    string? Codigo,
    string Nombre,
    string? Descripcion,
    bool Activo,
    string? Color,
    int? ObjStbCatalogoPadreID
);
