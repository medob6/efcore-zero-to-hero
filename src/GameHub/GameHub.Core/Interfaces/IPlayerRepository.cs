using GameHub.Core.Contracts;

namespace GameHub.Core.Interfaces;

public interface IPlayerRepository
{
    Task<IReadOnlyList<PlayerDto>> GetPageAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlayerMatchDto>> GetMatchesAsync(int playerId, CancellationToken cancellationToken = default);
}
