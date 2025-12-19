using Microsoft.EntityFrameworkCore;
using SAF.Application.Common;
using SAF.Domain.Common;
using SAF.Domain.STB;
using SAF.Infrastructure.Data;

namespace SAF.Infrastructure.Context;

public class SAFDbContext : DbContext
{
    private readonly ICurrentUserService _currentUserService;

    public SAFDbContext(
        DbContextOptions<SAFDbContext> options,
        ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<StbCatalogo> Catalogos => Set<StbCatalogo>();
    public DbSet<StbParametro> Parametros => Set<StbParametro>();
    public DbSet<StbUbicacionGeografica> UbicacionesGeograficas => Set<StbUbicacionGeografica>();
    public DbSet<StbEstructuraOrganizativa> EstructurasOrganizativas => Set<StbEstructuraOrganizativa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SAFDbContext).Assembly);
        modelBuilder.Seed();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.UsuarioCreacion = _currentUserService.UserId ?? "SYSTEM";
                entry.Entity.FechaCreacion = DateTime.Now;
                entry.Entity.Activo = true;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UsuarioModificacion = _currentUserService.UserId ?? "SYSTEM";
                entry.Entity.FechaModificacion = DateTime.Now;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }
}
