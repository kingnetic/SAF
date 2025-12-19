using Microsoft.EntityFrameworkCore;
using SAF.Domain.STB;
using SAF.Infrastructure.Context;

namespace SAF.Infrastructure.Repositories;

public class EstructuraOrganizativaRepository : Repository<StbEstructuraOrganizativa>, IEstructuraOrganizativaRepository
{
    public EstructuraOrganizativaRepository(SAFDbContext context) : base(context) { }

    public async Task<IReadOnlyList<StbEstructuraOrganizativa>> ObtenerActivosAsync() =>
        await _context.Set<StbEstructuraOrganizativa>()
            .Where(x => x.Activo)
            .ToListAsync();
}
