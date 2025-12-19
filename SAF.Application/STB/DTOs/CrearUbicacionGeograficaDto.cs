namespace SAF.Application.STB.DTOs;

public class CrearUbicacionGeograficaDto
{
    public string? Codigo { get; set; }
    public string? CodigoINEC { get; set; }
    public string Nombre { get; set; } = default!;
    public int ObjStbTipoUbicGeoID { get; set; }
    public int? ObjStbUbicGeoPadreID { get; set; }
    public int? ParentUbicacionGeoId { get; set; }
    public int? ObjStbDistritoID { get; set; }
}
