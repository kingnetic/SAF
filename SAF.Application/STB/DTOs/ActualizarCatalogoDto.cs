namespace SAF.Application.STB.DTOs;

public class ActualizarCatalogoDto
{
    public string? Codigo { get; set; }
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
    public byte? Nivel { get; set; }
    public int? ObjStbCatalogoPadreID { get; set; }
    public string? Color { get; set; }
    public bool Activo { get; set; }
}
