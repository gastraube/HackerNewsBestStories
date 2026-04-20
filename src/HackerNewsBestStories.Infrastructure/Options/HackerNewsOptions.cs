namespace HackerNewsBestStories.Infrastructure.Options;

/// <summary>
/// Configurações para integração com a Hacker News API.
/// Bound ao bloco "HackerNews" do appsettings.json.
/// </summary>
public sealed class HackerNewsOptions
{
    public const string SectionName = "HackerNews";

    /// <summary>URL base (deve terminar com /).</summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>Timeout por chamada individual ao HN, em segundos.</summary>
    public int TimeoutSeconds { get; set; } = 10;

    /// <summary>
    /// Número máximo de chamadas paralelas ao HN.
    /// Protege a API externa contra rajadas.
    /// </summary>
    public int MaxConcurrentRequests { get; set; } = 10;
}