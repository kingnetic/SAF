using Mapster;
using SAF.Application.Common;
using SAF.Application.STB.DTOs;
using SAF.Domain.Common;
using SAF.Domain.STB;

namespace SAF.Application.STB;

public class EstructuraOrganizativaService(IEstructuraOrganizativaRepository repo, IUnitOfWork unitOfWork)
{
    public async Task<Result<IReadOnlyList<EstructuraOrganizativaDto>>> ObtenerActivosAsync()
    {
        var data = await repo.ObtenerActivosAsync();
        return Result.Success(data.Adapt<IReadOnlyList<EstructuraOrganizativaDto>>());
    }

    public async Task<PagedResult<EstructuraOrganizativaDto>> GetPagedAsync(int page, int pageSize, bool? activo = null)
    {
        var predicate = activo.HasValue ? (System.Linq.Expressions.Expression<Func<StbEstructuraOrganizativa, bool>>)(x => x.Activo == activo.Value) : null;
        var (items, totalCount) = await repo.GetPagedAsync(page, pageSize, predicate, orderBy: q => q.OrderBy(x => x.NombreLargo));
        var dtos = items.Adapt<List<EstructuraOrganizativaDto>>();
        return PagedResult<EstructuraOrganizativaDto>.Create(dtos, totalCount, page, pageSize);
    }

    public async Task<Result<EstructuraOrganizativaDto>> GetByIdAsync(int id)
    {
        var entity = await repo.GetByIdAsync(id);
        if (entity == null) return Result<EstructuraOrganizativaDto>.Failure("No encontrado");
        return Result.Success(entity.Adapt<EstructuraOrganizativaDto>());
    }

    public async Task<Result> CrearAsync(CrearEstructuraOrganizativaDto dto)
    {
        var entity = dto.Adapt<StbEstructuraOrganizativa>();
        await repo.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> ActualizarAsync(int id, ActualizarEstructuraOrganizativaDto dto)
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
