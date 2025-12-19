using SAF.Domain.Common;

namespace SAF.Domain.STB;

public class StbCatalogo : AuditableEntity
{
    public int StbCatalogoID { get; set; }
    public string? Codigo { get; set; }
    public string Nombre { get; set; } = default!;
    public string? Descripcion { get; set; }
    public byte? Nivel { get; set; }
    public bool Reservado { get; set; }
    public int? ObjStbCatalogoPadreID { get; set; }
    public string? Color { get; set; }

    public StbCatalogo? Padre { get; set; }
}
