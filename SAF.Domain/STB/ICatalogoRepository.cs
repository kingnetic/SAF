using SAF.Domain.Common;

namespace SAF.Domain.STB;

public interface ICatalogoRepository : IRepository<StbCatalogo>
{
    Task<IReadOnlyList<StbCatalogo>> ObtenerActivosAsync();
}
