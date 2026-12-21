

using System.Text.Json.Serialization;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Who.Models;



internal sealed class WhoPublicationsResponse
{
    [JsonPropertyName("value")]
    public List<WhoPublication> Value { get; set; } = [];
}

