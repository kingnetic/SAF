namespace SAF.Application.STB.DTOs;

public class UbicacionGeograficaDto
{
    public int StbUbicacionGeograficaID { get; set; }
    public string? Codigo { get; set; }
    public string? CodigoINEC { get; set; }
    public string Nombre { get; set; } = default!;
    public bool Activo { get; set; }
    public int ObjStbTipoUbicGeoID { get; set; }
    public int? ObjStbUbicGeoPadreID { get; set; }
}
