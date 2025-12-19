using Mapster;
using SAF.Application.Common;
using SAF.Application.STB.DTOs;
using SAF.Domain.Common;
using SAF.Domain.STB;

namespace SAF.Application.STB;

public class UbicacionGeograficaService(IUbicacionGeograficaRepository repository, IUnitOfWork unitOfWork)
{
    public async Task<Result<IEnumerable<UbicacionGeograficaDto>>> ObtenerActivosAsync()
    {
        var entities = await repository.ObtenerActivosAsync();
        var dtos = entities.Adapt<IEnumerable<UbicacionGeograficaDto>>();
        return Result<IEnumerable<UbicacionGeograficaDto>>.Success(dtos);
    }

    public async Task<PagedResult<UbicacionGeograficaDto>> GetPagedAsync(int page, int pageSize, bool? activo = null)
    {
        var predicate = activo.HasValue ? (System.Linq.Expressions.Expression<Func<StbUbicacionGeografica, bool>>)(x => x.Activo == activo.Value) : null;
        var (items, totalCount) = await repository.GetPagedAsync(page, pageSize, predicate, orderBy: q => q.OrderBy(x => x.Nombre));
        var dtos = items.Adapt<List<UbicacionGeograficaDto>>();
        return PagedResult<UbicacionGeograficaDto>.Create(dtos, totalCount, page, pageSize);
    }

    public async Task<Result<UbicacionGeograficaDto>> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity == null) return Result<UbicacionGeograficaDto>.Failure("No encontrado");

        return Result.Success(entity.Adapt<UbicacionGeograficaDto>());
    }

    public async Task<Result<int>> CrearAsync(CrearUbicacionGeograficaDto dto)
    {
        var entity = dto.Adapt<StbUbicacionGeografica>();

        await repository.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();

        return Result<int>.Success(entity.StbUbicacionGeograficaID);
    }

    public async Task<Result> ActualizarAsync(int id, ActualizarUbicacionGeograficaDto dto)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity == null) return Result.Failure("No encontrado");

        dto.Adapt(entity);

        repository.Update(entity);
        await unitOfWork.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> EliminarAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        if (entity == null) return Result.Failure("No encontrado");

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync();
        return Result.Success();
    }
}
