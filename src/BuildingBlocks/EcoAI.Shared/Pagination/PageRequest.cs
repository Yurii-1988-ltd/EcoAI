

namespace EcoAI.Shared.Pagination;

public sealed record PageRequest
{
    private const int MaxPageSize = 100;

    public int Page { get; }
    public int PageSize { get; }

    public int Skip => (Page - 1) * PageSize;
    public int Take => PageSize;

    public PageRequest(int page = 1, int pageSize = 20)
    {
        Page = Math.Max(1, page);
        PageSize = Math.Clamp(pageSize, 1, MaxPageSize);
    }
}
