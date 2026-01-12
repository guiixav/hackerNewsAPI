using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;
using Hacker_News_API_Test.Services;
using Hacker_News_API_Test.Models;

namespace Hacker_News_API_Test.Tests;

public class BestStoriesServiceTests
{
    [Fact]
    public async Task GetBestStoriesAsync_Returns_Empty_When_No_BestIds()
    {
        var hnMock = new Mock<IHackerNewsClient>();
        hnMock.Setup(h => h.GetBestStoryIdsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<int>());

        var memory = new MemoryCache(new MemoryCacheOptions());
        var opts = Options.Create(new BestStoriesOptions());

        var svc = new BestStoriesService(hnMock.Object, memory, opts);

        var result = await svc.GetBestStoriesAsync(5, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetBestStoriesAsync_Returns_TopN_By_Score()
    {
        var hnMock = new Mock<IHackerNewsClient>();
        // arrange best ids
        var ids = new List<int> { 1, 2, 3, 4, 5, 6 };
        hnMock.Setup(h => h.GetBestStoryIdsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(ids);

        // arrange items
        hnMock.Setup(h => h.GetItemAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new StoryItem { Id = 1, Title = "A", By = "u1", Score = 10, Time = 1600000000, Descendants = 1, Url = "http://a" });
        hnMock.Setup(h => h.GetItemAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(new StoryItem { Id = 2, Title = "B", By = "u2", Score = 50, Time = 1600000001, Descendants = 2, Url = "http://b" });
        hnMock.Setup(h => h.GetItemAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(new StoryItem { Id = 3, Title = "C", By = "u3", Score = 30, Time = 1600000002, Descendants = 3, Url = "http://c" });
        hnMock.Setup(h => h.GetItemAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(new StoryItem { Id = 4, Title = "D", By = "u4", Score = 40, Time = 1600000003, Descendants = 4, Url = "http://d" });
        hnMock.Setup(h => h.GetItemAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(new StoryItem { Id = 5, Title = "E", By = "u5", Score = null, Time = 1600000004, Descendants = 5, Url = "http://e" });
        hnMock.Setup(h => h.GetItemAsync(6, It.IsAny<CancellationToken>())).ReturnsAsync(new StoryItem { Id = 6, Title = "F", By = "u6", Score = 20, Time = 1600000005, Descendants = 6, Url = "http://f" });

        var memory = new MemoryCache(new MemoryCacheOptions());
        var opts = Options.Create(new BestStoriesOptions { BestIdsCacheSeconds = 20, ItemCacheMinutes = 3 });

        var svc = new BestStoriesService(hnMock.Object, memory, opts);

        var result = await svc.GetBestStoriesAsync(3, CancellationToken.None);

        Assert.Equal(3, result.Length);
        Assert.Equal("B", result[0].Title); // score 50
        Assert.Equal("D", result[1].Title); // score 40
        Assert.Equal("C", result[2].Title); // score 30
    }
}
