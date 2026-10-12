namespace GameHub.Core.Entities;

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartsAt { get; set; }

    public ICollection<Match> Matches { get; set; } = new List<Match>();
}
