namespace GameHub.Core.Entities;

public class Match
{
    public int Id { get; set; }
    public MatchStatus Status { get; set; } = MatchStatus.Scheduled;
    public DateTime? PlayedAt { get; set; }

    public int TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;

    public ICollection<MatchPlayer> Players { get; set; } = new List<MatchPlayer>();
}
