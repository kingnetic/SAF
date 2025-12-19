namespace SAF.Application.STB.DTOs;

public record ParametroDto(
    int StbParametroID,
    string Nombre,
    string? Descripcion,
    string? ValorMin,
    string? ValorMax,
    string ColorValorMin,
    string ColorValorMax,
    bool Activo,
    int? ObjStbParametroPadreID
);
