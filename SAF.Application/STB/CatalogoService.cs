using Mapster;
using SAF.Application.Common;
using SAF.Application.STB.DTOs;
using SAF.Domain.Common;
using SAF.Domain.STB;

namespace SAF.Application.STB;

public class CatalogoService(ICatalogoRepository repo, IUnitOfWork unitOfWork)
{
    public async Task<Result<IReadOnlyList<CatalogoDto>>> ObtenerActivosAsync()
    {
        var data = await repo.ObtenerActivosAsync();
        return Result.Success(data.Adapt<IReadOnlyList<CatalogoDto>>());
    }

    public async Task<PagedResult<CatalogoDto>> GetPagedAsync(int page, int pageSize, bool? activo = null)
    {
        var predicate = activo.HasValue ? (System.Linq.Expressions.Expression<Func<StbCatalogo, bool>>)(x => x.Activo == activo.Value) : null;
        var (items, totalCount) = await repo.GetPagedAsync(page, pageSize, predicate, orderBy: q => q.OrderBy(x => x.Nombre));
        var dtos = items.Adapt<List<CatalogoDto>>();
        return PagedResult<CatalogoDto>.Create(dtos, totalCount, page, pageSize);
    }

    public async Task<Result<CatalogoDto>> GetByIdAsync(int id)
    {
        var entity = await repo.GetByIdAsync(id);
        if (entity == null) return Result<CatalogoDto>.Failure("No encontrado");
        return Result.Success(entity.Adapt<CatalogoDto>());
    }

    public async Task<Result> CrearAsync(CrearCatalogoDto dto)
    {
        var entity = dto.Adapt<StbCatalogo>();
        await repo.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> ActualizarAsync(int id, ActualizarCatalogoDto dto)
    {
        var entity = await repo.GetByIdAsync(id);
        if (entity == null) return Result.Failure("No encontrado");

        dto.Adapt(entity);
        repo.Update(entity);
        await unitOfWork.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> EliminarAsync(int id)
    {
        var entity = await repo.GetByIdAsync(id);
        if (entity == null) return Result.Failure("No encontrado");

        repo.Remove(entity);
        await unitOfWork.SaveChangesAsync();
        return Result.Success();
    }
}
