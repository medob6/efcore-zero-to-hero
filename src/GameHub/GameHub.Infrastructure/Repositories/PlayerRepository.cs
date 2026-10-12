using GameHub.Core.Contracts;
using GameHub.Core.Interfaces;
using GameHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Infrastructure.Repositories;

public class PlayerRepository(GameHubDbContext context) : IPlayerRepository
{
    public async Task<IReadOnlyList<PlayerDto>> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await context.Players
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PlayerDto(
                p.Id,
                p.Username,
                p.Wins,
                p.Losses,
                p.Version))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PlayerMatchDto>> GetMatchesAsync(
        int playerId,
        CancellationToken cancellationToken = default)
    {
        return await context.MatchPlayers
            .AsNoTracking()
            .Where(mp => mp.PlayerId == playerId)
            .OrderByDescending(mp => mp.Match.PlayedAt)
            .Select(mp => new PlayerMatchDto(
                mp.MatchId,
                mp.Match.Tournament.Name,
                mp.Score,
                mp.IsWinner,
                mp.Match.PlayedAt))
            .ToListAsync(cancellationToken);
    }
}
