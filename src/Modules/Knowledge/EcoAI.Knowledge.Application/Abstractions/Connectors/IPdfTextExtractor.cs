
namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public interface IPdfTextExtractor
{
    string Extract(byte[] content);
}
