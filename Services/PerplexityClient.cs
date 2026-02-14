using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Pplx.Models;

namespace Pplx.Services;

public class PerplexityClient
{
    private const string ApiUrl = "https://api.perplexity.ai/chat/completions";

    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;

    public PerplexityClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _apiKey = Environment.GetEnvironmentVariable("PPLX_API_KEY");
    }

    private string RequireApiKey()
    {
        return _apiKey ?? throw new InvalidOperationException(
            "PPLX_API_KEY environment variable is not set.\n" +
            "  Windows:  set PPLX_API_KEY=pplx-xxxxxxxx\n" +
            "  Linux:    export PPLX_API_KEY=pplx-xxxxxxxx");
    }

    public async IAsyncEnumerable<StreamResponse> StreamAsync(
        PerplexityRequest request,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        request.Stream = true;

        var json = JsonSerializer.Serialize(request);
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RequireApiKey());

        using var response = await _httpClient.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead,
            ct);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            var statusCode = (int)response.StatusCode;
            var message = statusCode switch
            {
                401 => "Invalid API key. Check your PPLX_API_KEY.",
                429 => "Rate limited. Please try again in a moment.",
                _ => $"API error {statusCode}: {errorBody}"
            };
            throw new HttpRequestException(message);
        }

        using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream);

        string? line;
        while ((line = await reader.ReadLineAsync(ct)) != null)
        {
            ct.ThrowIfCancellationRequested();

            if (string.IsNullOrEmpty(line))
                continue;

            if (!line.StartsWith("data: "))
                continue;

            var data = line["data: ".Length..];
            if (data == "[DONE]")
            {
                yield return new StreamResponse { IsDone = true };
                yield break;
            }

            PerplexityResponse? chunk;
            try
            {
                chunk = JsonSerializer.Deserialize<PerplexityResponse>(data);
            }
            catch
            {
                continue; // Skip malformed chunks
            }

            if (chunk == null)
                continue;

            var content = chunk.Choices?.FirstOrDefault()?.Delta?.Content;
            var finishReason = chunk.Choices?.FirstOrDefault()?.FinishReason;

            yield return new StreamResponse
            {
                Content = content,
                Citations = chunk.Citations,
                SearchResults = chunk.SearchResults,
                Usage = chunk.Usage,
                IsDone = finishReason == "stop"
            };
        }
    }
}
