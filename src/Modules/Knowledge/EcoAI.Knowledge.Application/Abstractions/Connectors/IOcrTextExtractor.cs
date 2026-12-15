

namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public interface IOcrTextExtractor
{
    Task<string> ExtractAsync(byte[] content, CancellationToken cancellationToken);
}
