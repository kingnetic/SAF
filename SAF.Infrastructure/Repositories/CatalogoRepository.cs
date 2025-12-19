using Microsoft.EntityFrameworkCore;
using SAF.Domain.STB;
using SAF.Infrastructure.Context;

namespace SAF.Infrastructure.Repositories;

public class CatalogoRepository : Repository<StbCatalogo>, ICatalogoRepository
{
    public CatalogoRepository(SAFDbContext context) : base(context) { }

    public Task<IReadOnlyList<StbCatalogo>> ObtenerActivosAsync() =>
        _context.Catalogos
            .Where(x => x.Activo && x.Reservado == false)
            .ToListAsync()
            .ContinueWith(task => (IReadOnlyList<StbCatalogo>)task.Result);
}
