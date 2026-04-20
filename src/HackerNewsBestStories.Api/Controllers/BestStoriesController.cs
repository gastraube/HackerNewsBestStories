using HackerNewsBestStories.Application.Abstractions;
using HackerNewsBestStories.Application.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace HackerNewsBestStories.Api.Controllers;

/// <summary>
/// Endpoints para consulta das melhores stories do Hacker News.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class BestStoriesController : ControllerBase
{
    private const int MaxAllowedCount = 500;

    private readonly IBestStoriesService _service;

    public BestStoriesController(IBestStoriesService service)
    {
        _service = service;
    }

    /// <summary>
    /// Retorna as N melhores stories do Hacker News, ordenadas por score (desc).
    /// </summary>
    /// <param name="count">Quantidade de stories a retornar (1 a 500).</param>
    /// <response code="200">Lista de stories.</response>
    /// <response code="400">Parâmetro count inválido.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<StoryResponse>>> Get(
        [FromQuery] int count = 10,
        CancellationToken cancellationToken = default)
    {
        if (count <= 0 || count > MaxAllowedCount)
        {
            return Problem(
                title: "Invalid count parameter",
                detail: $"count must be between 1 and {MaxAllowedCount}.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var stories = await _service.GetBestStoriesAsync(count, cancellationToken);
        return Ok(stories);
    }
}