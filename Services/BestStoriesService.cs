using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Hacker_News_API_Test.Models;

namespace Hacker_News_API_Test.Services;

public sealed class BestStoriesService : IBestStoriesService
{
    private readonly IHackerNewsClient _hnClient;
    private readonly IMemoryCache _cache;
    private readonly BestStoriesOptions _options;

    public BestStoriesService(IHackerNewsClient hnClient, IMemoryCache cache, IOptions<BestStoriesOptions> options)
    {
        _hnClient = hnClient;
        _cache = cache;
        _options = options.Value;
    }

    public async Task<BestStoryDto[]> GetBestStoriesAsync(int n, CancellationToken cancellationToken = default)
    {
        var bestIds = await _cache.GetOrCreateAsync("best_ids", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_options.BestIdsCacheSeconds);
            return await _hnClient.GetBestStoryIdsAsync(cancellationToken);
        });

        if (bestIds == null || bestIds.Count == 0)
        {
            return Array.Empty<BestStoryDto>();
        }


        var fetchTasks = bestIds.Select(id => _cache.GetOrCreateAsync($"item_{id}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_options.ItemCacheMinutes);
            return await _hnClient.GetItemAsync(id, cancellationToken);
        })).ToArray();

        var items = await Task.WhenAll(fetchTasks);

        var stories = items.Where(i => i != null && i.Score.HasValue)
            .OrderByDescending(i => i.Score)
            .Take(n)
            .Select(i => new BestStoryDto
            {
                Title = i!.Title,
                Uri = i.Url,
                PostedBy = i.By,
                Time = DateTimeOffset.FromUnixTimeSeconds(i.Time ?? 0).ToString("o"),
                Score = i.Score ?? 0,
                CommentCount = i.Descendants ?? 0
            })
            .ToArray();

        return stories;
    }
}
