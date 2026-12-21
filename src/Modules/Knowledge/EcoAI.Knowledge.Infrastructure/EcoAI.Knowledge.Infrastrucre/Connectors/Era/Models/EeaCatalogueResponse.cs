
using System.Text.Json.Serialization;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Era.Models;

internal sealed class EeaCatalogueResponse
{
    [JsonPropertyName("features")]
    public List<EeaCatalogueFeature> Features { get; set; } = [];
}

internal sealed class EeaCatalogueFeature
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("properties")]
    public EeaDataset Properties { get; set; } = new();
}
