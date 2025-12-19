using Mapster;
using SAF.Application.Common;
using SAF.Application.STB.DTOs;
using SAF.Domain.Common;
using SAF.Domain.STB;

namespace SAF.Application.STB;

public class ParametroService
{
    private readonly IParametroRepository _repo;
    private readonly IUnitOfWork _unitOfWork;

    public ParametroService(IParametroRepository repo, IUnitOfWork unitOfWork)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<ParametroDto>>> ObtenerActivosAsync()
    {
        var data = await _repo.ObtenerActivosAsync();
        return Result.Success(data.Adapt<IReadOnlyList<ParametroDto>>());
    }

    public async Task<PagedResult<ParametroDto>> GetPagedAsync(int page, int pageSize, bool? activo = null)
    {
        var predicate = activo.HasValue ? (System.Linq.Expressions.Expression<Func<StbParametro, bool>>)(x => x.Activo == activo.Value) : null;
        var (items, totalCount) = await _repo.GetPagedAsync(page, pageSize, predicate, orderBy: q => q.OrderBy(x => x.Nombre));
        var dtos = items.Adapt<List<ParametroDto>>();
        return PagedResult<ParametroDto>.Create(dtos, totalCount, page, pageSize);
    }

    public async Task<Result<ParametroDto>> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return Result<ParametroDto>.Failure("No encontrado");

        return Result.Success(entity.Adapt<ParametroDto>());
    }

    public async Task<Result> CrearAsync(CrearParametroDto dto)
    {
        var entity = dto.Adapt<StbParametro>();
        await _repo.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> ActualizarAsync(int id, ActualizarParametroDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return Result.Failure("No encontrado");

        dto.Adapt(entity);
        _repo.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> EliminarAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return Result.Failure("No encontrado");

        _repo.Remove(entity);
        await _unitOfWork.SaveChangesAsync();
        return Result.Success();
    }
}
