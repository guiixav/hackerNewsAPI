using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Hacker_News_API_Test.Services;

public interface IHackerNewsClient
{
    Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default);
    Task<StoryItem?> GetItemAsync(int id, CancellationToken cancellationToken = default);
}
