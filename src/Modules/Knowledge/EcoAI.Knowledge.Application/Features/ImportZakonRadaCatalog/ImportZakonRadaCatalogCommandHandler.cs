

using EcoAI.Domain;

using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.ImportZakonRadaCatalog;

internal sealed class ImportZakonRadaCatalogCommandHandler(
    ZakonRadaCatalogService catalogService)
    : ICommandHandler<ImportZakonRadaCatalogCommand, int>
{
    public async Task<Result<int>> Handle(
        ImportZakonRadaCatalogCommand request,
        CancellationToken cancellationToken)
    {
        var count = 0;

        await foreach (var document in catalogService.GetDocumentsAsync(cancellationToken))
        {
            count++;
        }

        return Result<int>.Success(count);
    }
}