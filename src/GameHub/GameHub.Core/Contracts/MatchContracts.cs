namespace GameHub.Core.Contracts;

public sealed record CreateMatchRequest(int TournamentId, IReadOnlyList<int> PlayerIds);
public sealed record PlayerScoreInput(int PlayerId, int Score);
public sealed record SubmitMatchResultRequest(IReadOnlyList<PlayerScoreInput> Scores);
