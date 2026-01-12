using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Hacker_News_API_Test.Models;

namespace Hacker_News_API_Test.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestStoriesController : ControllerBase
{
    private readonly Services.IBestStoriesService _service;

    public BestStoriesController(Services.IBestStoriesService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int n, CancellationToken cancellationToken = default)
    {
        if (n <= 0) return BadRequest("n must be greater than 0");
        if (n > 100) return BadRequest("n must be less than or equal to 100");

        var stories = await _service.GetBestStoriesAsync(n, cancellationToken);

        return Ok(stories);
    }
}
