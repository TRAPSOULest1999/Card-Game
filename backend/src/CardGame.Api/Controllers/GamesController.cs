using CardGame.Api.Contracts.Games;
using CardGame.Api.Mapping;
using CardGame.Application.UseCases.Games.CreateGame;
using CardGame.Application.UseCases.Games.GetGameById;
using CardGame.Application.UseCases.Games.ListGames;
using CardGame.Api.Http.Caching;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Net.Http.Headers;

namespace CardGame.Api.Controllers;

[ApiController]
[Route("api/v1/games")]
public sealed class GamesController : ControllerBase
{
    private readonly CreateGameHandler _create;
    private readonly GetGameByIdHandler _getById;
    private readonly ListGamesHandler _list;

    public GamesController(CreateGameHandler create, GetGameByIdHandler getById, ListGamesHandler list)
    {
        _create = create;
        _getById = getById;
        _list = list;
    }

    [HttpPost]
    [EnableRateLimiting("write")]
    public async Task<IActionResult> Create([FromBody] CreateGameRequest request, CancellationToken ct)
    {
        if (request.PlayerNames is { Count: > 0 } && request.PlayerNames.Count != 6)
            throw new ArgumentException("playerNames must contain exactly 6 names if provided.");

        var result = await _create.HandleAsync(new CreateGameCommand(request.PlayerNames), ct);

        var response = result.Game.ToResponse();

        return CreatedAtAction(nameof(GetById), new { id = response.GameId }, response);
    }

    [HttpGet("{id:guid}")]
    [EnableRateLimiting("read")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _getById.HandleAsync(new(id), ct);
        if (result is null)
            throw new KeyNotFoundException("Game not found.");

        var response = result.Game.ToResponse();

        var etag = ETagHelper.Generate(
            gameId: result.Game.Id,
            createdAtUtc: result.Game.CreatedAt,
            response: response
        );

        // Send validators on both 200 and 304 to enable cache revalidation.
        Response.Headers[HeaderNames.ETag] = etag;
        Response.Headers[HeaderNames.CacheControl] = "private, max-age=300";

        // Handle If-None-Match for conditional requests.
        if (Request.Headers.TryGetValue(HeaderNames.IfNoneMatch, out var inmValues))
        {
            // Header may contain multiple values: "etag1", "etag2"
            var inm = inmValues.ToString();

            // Compare by substring match to handle comma-separated lists.
            if (!string.IsNullOrWhiteSpace(inm) && inm.Contains(etag, StringComparison.Ordinal))
                return StatusCode(StatusCodes.Status304NotModified);
        }

        return Ok(response);
    }
    
    [HttpGet]
    [OutputCache(Duration = 20)]
    [ResponseCache(Duration = 20, Location = ResponseCacheLocation.Any)]
    [EnableRateLimiting("read")]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var result = await _list.HandleAsync(new(page, pageSize), ct);

        var response = new PagedGamesResponse(
            result.Items.Select(x => new GameSummaryResponse(x.GameId, x.CreatedAt)).ToList(),
            result.Page,
            result.PageSize,
            result.TotalItems,
            result.TotalPages
        );

        return Ok(response);
    }
    
}
