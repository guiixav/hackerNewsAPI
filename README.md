# Hacker News BestStories API

A small ASP.NET Core (.NET 10) REST API that returns the top `n` Hacker News stories ordered by `score`.

Quick start

1. Run the application:

   ```bash
   dotnet run --project Hacker_News_API-Test
   ```

   The app is configured to listen on `http://localhost:8080` by default. Example request:

   ```bash
   curl "http://localhost:8080/api/BestStories?n=10"
   ```

2. Run tests:

   ```bash
   dotnet test
   ```

Configuration

- The heuristics and cache durations are configurable in `appsettings.json` under the `BestStories` section:

  - `CandidateMultiplier` (default: 3) — how many times `n` to fetch as candidates
  - `MinCandidateCount` (default: 50) — minimum number of candidates to fetch
  - `BestIdsCacheSeconds` (default: 30) — cache duration (seconds) for the `beststories` id list
  - `ItemCacheMinutes` (default: 5) — cache duration (minutes) for individual item details

Assumptions made

- The API validates `n` and expects an integer in the range 1..100; requests outside this range return 400 (Bad Request).
- The heuristics used to fetch candidate IDs (multiplier and minimum candidate count) are configurable via `appsettings.json`. Defaults were chosen to balance accuracy and upstream load.
- In-memory caching is used for both the `beststories` ID list and individual items. This is acceptable for a single-instance test deployment; for multi-instance or production deployments a distributed cache (e.g. Redis) would be recommended.
- The service reduces load on the Hacker News API by caching IDs and item details for short durations. It assumes the Hacker News API is generally available and responsive.
- The algorithm fetches a superset of candidate items (using the configured multiplier/minimum) and then sorts them locally by `score` to pick the top `n`. This is a heuristic that works in practice but is not guaranteed to be 100% correct in every edge case.

Project structure

- `Controllers/BestStoriesController.cs` — API endpoint `GET /api/BestStories?n={n}`
- `Services/HackerNewsClient.cs` — simple client for Hacker News REST endpoints
- `Services/BestStoriesService.cs` — encapsulates caching, fetching and selection logic
- `Services/BestStoriesOptions.cs` — configuration options bound from `appsettings.json`
- `Models/BestStoryDto.cs` — DTO returned by the API
- `Tests/BestStoriesServiceTests.cs` — unit tests (xUnit + Moq) placed inside the main project under `Tests/`.


Potential enhancements (if more time available)

- Add resilient HTTP policies (retries, circuit-breaker, backoff) using Polly.
- Add rate-limiting or request throttling to protect the upstream Hacker News API.
- Replace in-memory cache with a distributed cache (Redis) for multi-instance deployments.
- Add more unit/integration tests and increase coverage; add contract tests for the Hacker News client.
- Add a Dockerfile and a GitHub Actions workflow to build, test and publish images and run CI on push/PR.
- Support streaming or partial responses for very large `n` requests.

