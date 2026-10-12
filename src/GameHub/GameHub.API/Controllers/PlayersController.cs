using GameHub.Core.Contracts;
using GameHub.Core.Entities;
using GameHub.Core.Interfaces;
using GameHub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController(
    IPlayerRepository playerRepository,
    GameHubDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PlayerDto>>> GetPlayers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var players = await playerRepository.GetPageAsync(page, pageSize, cancellationToken);
        return Ok(players);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlayerDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var player = await context.Players
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PlayerDto(p.Id, p.Username, p.Wins, p.Losses, p.Version))
            .FirstOrDefaultAsync(cancellationToken);

        return player is null ? NotFound() : Ok(player);
    }

    [HttpGet("{id:int}/matches")]
    public async Task<ActionResult<IReadOnlyList<PlayerMatchDto>>> GetMatches(
        int id,
        CancellationToken cancellationToken)
    {
        var exists = await context.Players.AsNoTracking()
            .AnyAsync(p => p.Id == id, cancellationToken);

        if (!exists)
            return NotFound();

        return Ok(await playerRepository.GetMatchesAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<PlayerDto>> Create(
        CreatePlayerRequest request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        if (username.Length is < 3 or > 50)
            return BadRequest("Username must contain 3 to 50 characters.");

        var player = new Player { Username = username };
        context.Players.Add(player);
        await context.SaveChangesAsync(cancellationToken);

        var dto = new PlayerDto(player.Id, player.Username, player.Wins, player.Losses, player.Version);
        return CreatedAtAction(nameof(GetById), new { id = player.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PlayerDto>> Update(
        int id,
        UpdatePlayerRequest request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        if (username.Length is < 3 or > 50)
            return BadRequest("Username must contain 3 to 50 characters.");

        var player = new Player
        {
            Id = id,
            Username = username,
            Version = request.Version
        };

        context.Attach(player);

        context.Entry(player).Property(p => p.Username).IsModified = true;
        context.Entry(player).Property(p => p.Version).OriginalValue = request.Version;
        context.Entry(player).Property(p => p.Version).IsModified = true;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await context.Players.AsNoTracking()
                .AnyAsync(p => p.Id == id, cancellationToken);

            if (!exists)
                return NotFound();

            return Conflict(new
            {
                message = "The player changed after you read it. Reload the latest representation and retry."
            });
        }

        var updated = await context.Players
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PlayerDto(p.Id, p.Username, p.Wins, p.Losses, p.Version))
            .FirstAsync(cancellationToken);

        return Ok(updated);
    }
}
