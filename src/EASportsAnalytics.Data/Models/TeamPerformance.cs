namespace EASportsAnalytics.Data.Models;

public class TeamPerformance
{
    public int Id { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public DateTime MatchDate { get; set; }
    public int GoalsScored { get; set; }
    public int GoalsConceded { get; set; }
    public int Possession { get; set; }
    public int ShotsOnTarget { get; set; }
    public int PassAccuracy { get; set; }
    public int Tackles { get; set; }
    public int Interceptions { get; set; }
    public string Opponent { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty; // Win, Draw, Loss
    public decimal ExpectedGoals { get; set; }
    public decimal ExpectedGoalsAgainst { get; set; }
}


