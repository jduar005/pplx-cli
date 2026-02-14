using System.Text.Json.Serialization;

namespace Pplx.Models;

public class PplxConfig
{
    [JsonPropertyName("default_model")]
    public string DefaultModel { get; set; } = "sonar";

    [JsonPropertyName("system_prompt")]
    public string? SystemPrompt { get; set; }

    [JsonPropertyName("search_domain_filter")]
    public List<string>? SearchDomainFilter { get; set; }
}
