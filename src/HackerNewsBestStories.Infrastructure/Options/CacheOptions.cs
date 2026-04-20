namespace HackerNewsBestStories.Infrastructure.Options;

/// <summary>
/// TTLs do cache in-memory. Bound ao bloco "Cache" do appsettings.json.
/// </summary>
public sealed class CacheOptions
{
    public const string SectionName = "Cache";

    /// <summary>TTL da lista de IDs das best stories.</summary>
    public int BestStoriesTtlSeconds { get; set; } = 60;

    /// <summary>TTL dos detalhes individuais de cada story.</summary>
    public int StoryDetailsTtlSeconds { get; set; } = 300;
}