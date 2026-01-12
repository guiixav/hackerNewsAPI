namespace Hacker_News_API_Test.Services;

public sealed class BestStoriesOptions
{
    public int BestIdsCacheSeconds { get; set; } = 30;
    public int ItemCacheMinutes { get; set; } = 5;
}
