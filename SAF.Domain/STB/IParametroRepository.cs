using SAF.Domain.Common;

namespace SAF.Domain.STB;

public interface IParametroRepository : IRepository<StbParametro>
{
    Task<IReadOnlyList<StbParametro>> ObtenerActivosAsync();
}
