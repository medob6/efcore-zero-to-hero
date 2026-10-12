namespace GameHub.Core.Contracts;

public sealed record CreateTournamentRequest(string Name, DateTime StartsAt);
public sealed record MatchPlayerDto(int PlayerId, string Username, int Score, bool IsWinner);
public sealed record TournamentMatchDto(int MatchId, string Status, DateTime? PlayedAt, IReadOnlyList<MatchPlayerDto> Players);
public sealed record TournamentDetailsDto(int Id, string Name, DateTime StartsAt, IReadOnlyList<TournamentMatchDto> Matches);
