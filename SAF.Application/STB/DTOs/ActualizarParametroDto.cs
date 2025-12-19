namespace SAF.Application.STB.DTOs;

public class ActualizarParametroDto
{
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
    public string? ValorMin { get; set; }
    public string? ValorMax { get; set; }
    public string ColorValorMin { get; set; } = default!;
    public string ColorValorMax { get; set; } = default!;
    public byte Nivel { get; set; }
    public int? ObjStbParametroPadreID { get; set; }
    public bool Activo { get; set; }
}
