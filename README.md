# Hacker News Best Stories API

ASP.NET Core (.NET 9) API that returns the best *n* stories from the Hacker News API, ordered by score (descending).

## How to run

Requires [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

```bash
git clone https://github.com/gastraube/HackerNewsBestStories.git
cd HackerNewsBestStories
dotnet run --project src/HackerNewsBestStories.Api
```

Swagger UI: `https://localhost:7XXX/swagger`

## Endpoint

`GET /api/bestStories?count=10` — returns up to `count` stories (1–500, default 10).

```json
[
  {
    "title": "A uBlock Origin update was rejected from the Chrome Web Store",
    "uri": "https://github.com/uBlockOrigin/uBlock-issues/issues/745",
    "postedBy": "ismaildonmez",
    "time": "2019-10-12T13:43:01+00:00",
    "score": 1716,
    "commentCount": 572
  }
]
```

## How it avoids overloading Hacker News

- **Two-level `IMemoryCache`** — IDs list cached 60s, story details 300s. After the first request, concurrent callers share cached data; HN is hit once per TTL window, not per request.
- **Controlled parallelism** via `SemaphoreSlim` — cold-cache fetches capped at 10 concurrent calls. The service is a singleton so this limit is process-wide.
- **Resilience pipeline** (`Microsoft.Extensions.Http.Resilience` / Polly) — retry with exponential backoff, timeouts, and circuit breaker on every outbound call.

All tunables live in `appsettings.json`.

## Architecture

```
Api            → Controllers, Program.cs
Application    → Interfaces, DTOs, domain models (depends on nothing)
Infrastructure → HttpClient, cache, HN integration
```

`HackerNewsItem` (external) is translated to `StoryResponse` (our contract) inside the service — upstream changes don't leak to clients.

## Assumptions

- Max `count = 500`; larger values return 400.
- Scores may be up to 5 minutes stale — acceptable trade-off for the load reduction.
- In-memory cache assumes a single instance.
- Deleted or incomplete HN items are filtered out silently.

## Enhancements given more time

- Unit tests (xUnit + Moq) for the service and integration tests via `WebApplicationFactory`.
- Distributed cache (Redis via `IDistributedCache`) for horizontal scaling.
- Request coalescing to prevent cache-stampede on TTL expiration.
- Background cache refresh (`IHostedService`) so users never pay cold-fetch latency.
- Server-side rate limiting, OpenTelemetry observability, Dockerfile, health checks.

## Tech

.NET 9 · ASP.NET Core · `IHttpClientFactory` · `IMemoryCache` · Polly · Swashbuckle