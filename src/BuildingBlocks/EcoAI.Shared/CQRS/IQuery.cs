using EcoAI.Domain;
using MediatR;

namespace EcoAI.Shared.CQRS;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;