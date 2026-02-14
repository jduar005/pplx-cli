using System.Text.Json.Serialization;

namespace Pplx.Models;

public class PerplexityRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "sonar";

    [JsonPropertyName("messages")]
    public List<ChatMessage> Messages { get; set; } = [];

    [JsonPropertyName("stream")]
    public bool Stream { get; set; } = true;

    [JsonPropertyName("search_recency_filter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SearchRecencyFilter { get; set; }

    [JsonPropertyName("search_domain_filter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? SearchDomainFilter { get; set; }
}
