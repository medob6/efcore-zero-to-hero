using GameHub.Core.Contracts;
using GameHub.Core.Entities;
using GameHub.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchesController(GameHubDbContext context) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> Create(
        CreateMatchRequest request,
        CancellationToken cancellationToken)
    {
        var playerIds = request.PlayerIds.Distinct().ToList();
        if (playerIds.Count < 2)
            return BadRequest("A match needs at least two distinct players.");

        var tournamentExists = await context.Tournaments
            .AnyAsync(t => t.Id == request.TournamentId, cancellationToken);

        if (!tournamentExists)
            return BadRequest("Tournament does not exist.");

        var existingPlayerIds = await context.Players
            .Where(p => playerIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        if (existingPlayerIds.Count != playerIds.Count)
            return BadRequest("One or more players do not exist.");

        var match = new Match
        {
            TournamentId = request.TournamentId,
            Players = playerIds
                .Select(id => new MatchPlayer { PlayerId = id })
                .ToList()
        };

        context.Matches.Add(match);
        await context.SaveChangesAsync(cancellationToken);

        return Created($"/api/matches/{match.Id}", new { match.Id });
    }

    [HttpPost("{id:int}/result")]
    public async Task<ActionResult> SubmitResult(
        int id,
        SubmitMatchResultRequest request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var match = await context.Matches
            .Include(m => m.Players)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (match is null)
            return NotFound();

        if (match.Status == MatchStatus.Completed)
            return Conflict("This match already has a result.");

        var submitted = request.Scores
            .GroupBy(s => s.PlayerId)
            .ToDictionary(g => g.Key, g => g.Last().Score);

        var expectedIds = match.Players.Select(mp => mp.PlayerId).OrderBy(x => x).ToArray();
        var submittedIds = submitted.Keys.OrderBy(x => x).ToArray();

        if (!expectedIds.SequenceEqual(submittedIds))
            return BadRequest("Submit exactly one score for every player in the match.");

        var maxScore = submitted.Values.Max();
        var winners = submitted.Where(x => x.Value == maxScore).Select(x => x.Key).ToList();

        if (winners.Count != 1)
            return BadRequest("This practice API requires one unique winner.");

        var winnerId = winners[0];

        foreach (var matchPlayer in match.Players)
        {
            matchPlayer.Score = submitted[matchPlayer.PlayerId];
            matchPlayer.IsWinner = matchPlayer.PlayerId == winnerId;
        }

        match.Status = MatchStatus.Completed;
        match.PlayedAt = DateTime.UtcNow;

        // Save point #1: persist the match result inside the still-open transaction.
        await context.SaveChangesAsync(cancellationToken);

        var playerIds = match.Players.Select(mp => mp.PlayerId).ToList();
        var players = await context.Players
            .Where(p => playerIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        foreach (var player in players)
        {
            if (player.Id == winnerId)
                player.Wins++;
            else
                player.Losses++;
        }

        // Save point #2: update player statistics.
        // If this fails, rolling back the transaction also undoes save point #1.
        await context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return Ok(new { match.Id, WinnerId = winnerId });
    }
}
