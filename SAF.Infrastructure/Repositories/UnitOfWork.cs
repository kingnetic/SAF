using SAF.Domain.Common;
using SAF.Infrastructure.Context;

namespace SAF.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SAFDbContext _context;

    public UnitOfWork(SAFDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
