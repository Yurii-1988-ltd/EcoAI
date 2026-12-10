using EcoAI.Domain;
using MediatR;

namespace EcoAI.Shared.CQRS;

public interface ICommand : IRequest<Result>;

public interface ICommand<TResponse> : IRequest<Result<TResponse>>;