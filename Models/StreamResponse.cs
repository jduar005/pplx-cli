namespace Pplx.Models;

public class StreamResponse
{
    public string? Content { get; set; }
    public List<string>? Citations { get; set; }
    public List<SearchResult>? SearchResults { get; set; }
    public bool IsDone { get; set; }
    public Usage? Usage { get; set; }
}
