namespace GameHub.Core.Entities;

public class Player
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Wins { get; set; }
    public int Losses { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();

    public ICollection<MatchPlayer> Matches { get; set; } = new List<MatchPlayer>();
}
