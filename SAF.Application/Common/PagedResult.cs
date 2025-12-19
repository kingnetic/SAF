namespace SAF.Application.Common;

public class PagedResult<T> : Result<List<T>>
{
    public int CurrentPage { get; init; }
    public int TotalPages { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;

    public static PagedResult<T> Create(List<T> items, int count, int pageNumber, int pageSize)
    {
        return new PagedResult<T>
        {
            IsSuccess = true,
            Value = items,
            TotalCount = count,
            PageSize = pageSize,
            CurrentPage = pageNumber,
            TotalPages = (int)Math.Ceiling(count / (double)pageSize)
        };
    }
}
