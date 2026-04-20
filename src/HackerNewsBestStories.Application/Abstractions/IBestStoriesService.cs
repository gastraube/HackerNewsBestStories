using HackerNewsBestStories.Application.Dtos;

namespace HackerNewsBestStories.Application.Abstractions;

/// <summary>
/// Caso de uso: buscar as N melhores stories do Hacker News, ordenadas por score desc.
/// </summary>
public interface IBestStoriesService
{
    Task<IReadOnlyList<StoryResponse>> GetBestStoriesAsync(int count, CancellationToken cancellationToken = default);
}