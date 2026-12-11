
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.ImportZakonRadaCatalog;

public sealed record ImportZakonRadaCatalogCommand() : ICommand<int>;

