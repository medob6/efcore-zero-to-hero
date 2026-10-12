namespace GameHub.Core.Contracts;

public sealed record CreatePlayerRequest(string Username);
public sealed record UpdatePlayerRequest(string Username, Guid Version);
public sealed record PlayerDto(int Id, string Username, int Wins, int Losses, Guid Version);
public sealed record PlayerMatchDto(int MatchId, string Tournament, int Score, bool IsWinner, DateTime? PlayedAt);
