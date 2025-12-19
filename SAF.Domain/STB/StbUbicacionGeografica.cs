using SAF.Domain.Common;

namespace SAF.Domain.STB;

public class StbUbicacionGeografica : AuditableEntity
{
    public int StbUbicacionGeograficaID { get; set; }

    public string? Codigo { get; set; }
    public string? CodigoINEC { get; set; }

    public string Nombre { get; set; } = default!;

    public bool? Reservado { get; set; }

    public int ObjStbTipoUbicGeoID { get; set; }
    public int? ObjStbUbicGeoPadreID { get; set; }
    public int? ParentUbicacionGeoId { get; set; }
    public int? ObjStbDistritoID { get; set; }


    public StbUbicacionGeografica? Padre { get; set; }
}
