using SAF.Domain.Common;

namespace SAF.Domain.STB;

public class StbEstructuraOrganizativa : AuditableEntity
{
    public int StbEstructuraOrganizativaID { get; set; }

    public string Codigo { get; set; } = default!;
    public string? CentroCosto { get; set; }
    public string? NombreCorto { get; set; }
    public string NombreLargo { get; set; } = default!;

    public int? ObjStbClasificDependenciaID { get; set; }
    public int? ObjStbTipoEstructuraOrgID { get; set; }
    public int? ObjStbEstructuraOrgPadreID { get; set; }

    public int? ObjAnio { get; set; }


    public StbEstructuraOrganizativa? Padre { get; set; }
}
