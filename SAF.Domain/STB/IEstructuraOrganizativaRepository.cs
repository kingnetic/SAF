using SAF.Domain.Common;

namespace SAF.Domain.STB;

public interface IEstructuraOrganizativaRepository : IRepository<StbEstructuraOrganizativa>
{
    Task<IReadOnlyList<StbEstructuraOrganizativa>> ObtenerActivosAsync();
}
