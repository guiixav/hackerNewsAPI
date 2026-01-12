using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Hacker_News_API_Test.Services;

public sealed class HackerNewsClient : IHackerNewsClient
{
    private readonly HttpClient _httpClient;

    public HackerNewsClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<List<int>>("beststories.json", cancellationToken) ?? new List<int>();
    }

    public async Task<StoryItem?> GetItemAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<StoryItem>($"item/{id}.json", cancellationToken);
    }
}

public class StoryItem
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("by")] public string? By { get; set; }
    [JsonPropertyName("descendants")] public int? Descendants { get; set; }
    [JsonPropertyName("score")] public int? Score { get; set; }
    [JsonPropertyName("time")] public long? Time { get; set; }
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("url")] public string? Url { get; set; }
}
