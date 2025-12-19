namespace SAF.Application.STB.DTOs;

public record EstructuraOrganizativaDto(
    int StbEstructuraOrganizativaID,
    string Codigo,
    string? CentroCosto,
    string? NombreCorto,
    string NombreLargo,
    bool Activo,
    int? ObjStbClasificDependenciaID,
    int? ObjStbTipoEstructuraOrgID,
    int? ObjStbEstructuraOrgPadreID,
    int? ObjAnio
);
