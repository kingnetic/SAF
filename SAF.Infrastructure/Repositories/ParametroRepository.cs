using Microsoft.EntityFrameworkCore;
using SAF.Domain.STB;
using SAF.Infrastructure.Context;

namespace SAF.Infrastructure.Repositories;

public class ParametroRepository : Repository<StbParametro>, IParametroRepository
{
    public ParametroRepository(SAFDbContext context) : base(context) { }

    public Task<IReadOnlyList<StbParametro>> ObtenerActivosAsync() =>
        _context.Parametros
            .Where(x => x.Activo && (x.Reservado == null || x.Reservado == false))
            .ToListAsync()
            .ContinueWith(task => (IReadOnlyList<StbParametro>)task.Result);
}
