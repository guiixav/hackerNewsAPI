using System.Threading;
using System.Threading.Tasks;
using Hacker_News_API_Test.Models;

namespace Hacker_News_API_Test.Services;

public interface IBestStoriesService
{
    Task<BestStoryDto[]> GetBestStoriesAsync(int n, CancellationToken cancellationToken = default);
}
