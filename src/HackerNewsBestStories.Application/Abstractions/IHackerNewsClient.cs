using HackerNewsBestStories.Application.Models;

namespace HackerNewsBestStories.Application.Abstractions;

/// <summary>
/// Abstração para o cliente HTTP do Hacker News.
/// Implementada em Infrastructure; permite mocking em testes e substituição da fonte de dados.
/// </summary>
public interface IHackerNewsClient
{
    /// <summary>Retorna os IDs das melhores stories, na ordem do HN (já ordenadas por score).</summary>
    Task<IReadOnlyList<long>> GetBestStoryIdsAsync(CancellationToken cancellationToken = default);

    /// <summary>Retorna os detalhes de um item. Pode retornar null se o item não existir.</summary>
    Task<HackerNewsItem?> GetItemAsync(long id, CancellationToken cancellationToken = default);
}