
using System.Text.Json.Serialization;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Era.Models;



internal sealed class EeaDataset
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Abstract { get; set; }

    [JsonPropertyName("identifier")]
    public string? ResourceIdentifier { get; set; }

    [JsonPropertyName("updated")]
    public DateTime? DateStamp { get; set; }
}