using SAF.Domain.Common;

namespace SAF.Domain.STB;

public class StbParametro : AuditableEntity
{
    public int StbParametroID { get; set; }
    public string? Codigo { get; set; }
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
    public string? ValorMin { get; set; }
    public string? ValorMax { get; set; }
    public string ColorValorMin { get; set; } = default!;
    public string ColorValorMax { get; set; } = default!;
    public byte Nivel { get; set; }
    public bool? Reservado { get; set; }
    public int? ObjStbParametroPadreID { get; set; }

    public StbParametro? Padre { get; set; }
}
