using EcoAI.Shared.Pagination;

namespace EcoAI.Shared.CQRS;

public abstract record PagedQuery<TResponse>(
    int Page = 1,
    int PageSize = 20)
    : IQuery<PagedResult<TResponse>>;