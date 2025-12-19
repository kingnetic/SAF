using SAF.Domain.Common;

namespace SAF.Domain.STB;

public interface IUbicacionGeograficaRepository : IRepository<StbUbicacionGeografica>
{
    Task<IReadOnlyList<StbUbicacionGeografica>> ObtenerActivosAsync();
}
