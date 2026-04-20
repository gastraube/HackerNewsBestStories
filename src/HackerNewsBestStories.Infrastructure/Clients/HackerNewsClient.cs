using System.Net;
using System.Net.Http.Json;
using HackerNewsBestStories.Application.Abstractions;
using HackerNewsBestStories.Application.Models;
using Microsoft.Extensions.Logging;

namespace HackerNewsBestStories.Infrastructure.Clients;

/// <summary>
/// Cliente HTTP tipado para a Hacker News API.
/// Resiliência (retry, timeout, circuit breaker) é aplicada via pipeline do Polly,
/// configurado em Program.cs — esta classe permanece focada apenas em emitir requisições.
/// </summary>
public sealed class HackerNewsClient : IHackerNewsClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HackerNewsClient> _logger;

    public HackerNewsClient(HttpClient httpClient, ILogger<HackerNewsClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<long>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default)
    {
        // URL relativa — a BaseAddress já foi configurada no Program.cs.
        var ids = await _httpClient.GetFromJsonAsync<long[]>(
            "beststories.json",
            cancellationToken);

        return ids ?? Array.Empty<long>();
    }

    public async Task<HackerNewsItem?> GetItemAsync(long id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<HackerNewsItem>(
                $"item/{id}.json",
                cancellationToken);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Item deletado/inexistente — não é um erro fatal, apenas ausência.
            _logger.LogWarning("Hacker News item {Id} not found", id);
            return null;
        }
    }
}