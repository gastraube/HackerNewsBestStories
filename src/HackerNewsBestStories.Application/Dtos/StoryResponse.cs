namespace HackerNewsBestStories.Application.Dtos;

/// <summary>
/// Representa uma story retornada pela nossa API, no formato especificado no enunciado.
/// </summary>
public sealed record StoryResponse(
    string Title,
    string Uri,
    string PostedBy,
    DateTimeOffset Time,
    int Score,
    int CommentCount
);