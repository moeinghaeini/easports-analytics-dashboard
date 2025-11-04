namespace EASportsAnalytics.Data.Models;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty;
    public int OverallRating { get; set; }
    public int Pace { get; set; }
    public int Shooting { get; set; }
    public int Passing { get; set; }
    public int Dribbling { get; set; }
    public int Defending { get; set; }
    public int Physicality { get; set; }
    public decimal MarketValue { get; set; }
    public int Age { get; set; }
    public string Nationality { get; set; } = string.Empty;
}


