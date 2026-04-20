using System.Text.Json.Serialization;

namespace HackerNewsBestStories.Application.Models;

/// <summary>
/// Representa um item retornado pela Hacker News API (/v0/item/{id}.json).
/// Campos anuláveis refletem que o HN pode omitir propriedades dependendo do tipo do item.
/// </summary>
public sealed class HackerNewsItem
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("by")]
    public string? By { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("score")]
    public int Score { get; set; }

    /// <summary>Unix timestamp em segundos (padrão do HN).</summary>
    [JsonPropertyName("time")]
    public long Time { get; set; }

    /// <summary>Número total de comentários (HN chama de "descendants").</summary>
    [JsonPropertyName("descendants")]
    public int Descendants { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }
}