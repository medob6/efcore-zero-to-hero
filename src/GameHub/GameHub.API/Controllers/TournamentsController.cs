using GameHub.Core.Contracts;
using GameHub.Core.Entities;
using GameHub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TournamentsController(GameHubDbContext context) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> Create(
        CreateTournamentRequest request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (name.Length is < 3 or > 100)
            return BadRequest("Tournament name must contain 3 to 100 characters.");

        var tournament = new Tournament
        {
            Name = name,
            StartsAt = request.StartsAt
        };

        context.Tournaments.Add(tournament);
        await context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = tournament.Id }, new { tournament.Id });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TournamentDetailsDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var tournament = await context.Tournaments
            .AsNoTracking()
            .Include(t => t.Matches)
                .ThenInclude(m => m.Players)
                    .ThenInclude(mp => mp.Player)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tournament is null)
            return NotFound();

        var dto = new TournamentDetailsDto(
            tournament.Id,
            tournament.Name,
            tournament.StartsAt,
            tournament.Matches
                .OrderBy(m => m.Id)
                .Select(m => new TournamentMatchDto(
                    m.Id,
                    m.Status.ToString(),
                    m.PlayedAt,
                    m.Players
                        .OrderBy(mp => mp.PlayerId)
                        .Select(mp => new MatchPlayerDto(
                            mp.PlayerId,
                            mp.Player.Username,
                            mp.Score,
                            mp.IsWinner))
                        .ToList()))
                .ToList());

        return Ok(dto);
    }
}
