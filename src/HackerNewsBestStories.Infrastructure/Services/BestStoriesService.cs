using HackerNewsBestStories.Application.Abstractions;
using HackerNewsBestStories.Application.Dtos;
using HackerNewsBestStories.Application.Models;
using HackerNewsBestStories.Infrastructure.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HackerNewsBestStories.Infrastructure.Services;

/// <summary>
/// Orquestra a busca das N melhores stories do Hacker News.
/// Aplica cache em 2 camadas (lista de IDs + detalhes por story) e
/// paralelismo controlado para não sobrecarregar a API externa.
/// </summary>
public sealed class BestStoriesService : IBestStoriesService
{
    private const string BestStoryIdsCacheKey = "best_story_ids";
    private const string StoryCacheKeyPrefix = "story_";

    private readonly IHackerNewsClient _client;
    private readonly IMemoryCache _cache;
    private readonly CacheOptions _cacheOptions;
    private readonly SemaphoreSlim _semaphore;
    private readonly ILogger<BestStoriesService> _logger;

    public BestStoriesService(
        IHackerNewsClient client,
        IMemoryCache cache,
        IOptions<CacheOptions> cacheOptions,
        IOptions<HackerNewsOptions> hnOptions,
        ILogger<BestStoriesService> logger)
    {
        _client = client;
        _cache = cache;
        _cacheOptions = cacheOptions.Value;
        _semaphore = new SemaphoreSlim(hnOptions.Value.MaxConcurrentRequests);
        _logger = logger;
    }

    public async Task<IReadOnlyList<StoryResponse>> GetBestStoriesAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        if (count <= 0)
        {
            return Array.Empty<StoryResponse>();
        }

        // 1. Pega a lista de IDs (do cache ou do HN)
        var allIds = await GetBestStoryIdsCachedAsync(cancellationToken);

        // 2. Recorta os N primeiros (a lista já vem ordenada por score do HN)
        var selectedIds = allIds.Take(count).ToArray();

        // 3. Busca os detalhes em paralelo controlado
        var tasks = selectedIds.Select(id => GetStoryCachedAsync(id, cancellationToken));
        var items = await Task.WhenAll(tasks);

        // 4. Mapeia pro DTO, filtra nulls (items deletados) e reordena por score
        return items
            .Where(i => i is not null && !string.IsNullOrEmpty(i.Title))
            .Select(i => MapToResponse(i!))
            .OrderByDescending(s => s.Score)
            .ToArray();
    }

    private async Task<IReadOnlyList<long>> GetBestStoryIdsCachedAsync(CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(BestStoryIdsCacheKey, out IReadOnlyList<long>? cached) && cached is not null)
        {
            return cached;
        }

        var ids = await _client.GetBestStoryIdsAsync(cancellationToken);

        _cache.Set(
            BestStoryIdsCacheKey,
            ids,
            TimeSpan.FromSeconds(_cacheOptions.BestStoriesTtlSeconds));

        return ids;
    }

    private async Task<HackerNewsItem?> GetStoryCachedAsync(long id, CancellationToken cancellationToken)
    {
        var key = StoryCacheKeyPrefix + id;

        if (_cache.TryGetValue(key, out HackerNewsItem? cached))
        {
            return cached;
        }

        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            // Re-check dentro do lock: outra task pode ter cacheado enquanto esperávamos.
            if (_cache.TryGetValue(key, out cached))
            {
                return cached;
            }

            var item = await _client.GetItemAsync(id, cancellationToken);

            if (item is not null)
            {
                _cache.Set(
                    key,
                    item,
                    TimeSpan.FromSeconds(_cacheOptions.StoryDetailsTtlSeconds));
            }

            return item;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static StoryResponse MapToResponse(HackerNewsItem item) => new(
        Title: item.Title ?? string.Empty,
        Uri: item.Url ?? string.Empty,
        PostedBy: item.By ?? string.Empty,
        Time: DateTimeOffset.FromUnixTimeSeconds(item.Time),
        Score: item.Score,
        CommentCount: item.Descendants
    );
}