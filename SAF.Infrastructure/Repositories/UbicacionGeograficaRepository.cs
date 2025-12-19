using Microsoft.EntityFrameworkCore;
using SAF.Domain.STB;
using SAF.Infrastructure.Context;

namespace SAF.Infrastructure.Repositories;

public class UbicacionGeograficaRepository : Repository<StbUbicacionGeografica>, IUbicacionGeograficaRepository
{
    public UbicacionGeograficaRepository(SAFDbContext context) : base(context) { }

    public async Task<IReadOnlyList<StbUbicacionGeografica>> ObtenerActivosAsync() =>
        await _context.UbicacionesGeograficas
            .Where(x => x.Activo && x.Reservado != true)
            .ToListAsync();
}
