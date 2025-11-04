namespace EASportsAnalytics.Data.Models;

public class BacktestResult
{
    public int Id { get; set; }
    public string StrategyName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalReturn { get; set; }
    public decimal WinRate { get; set; }
    public int TotalMatches { get; set; }
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
    public List<BacktestPeriod> Periods { get; set; } = new();
    public DateTime CreatedDate { get; set; }
}

public class BacktestPeriod
{
    public DateTime Date { get; set; }
    public decimal CumulativeReturn { get; set; }
    public decimal PeriodReturn { get; set; }
    public int MatchesPlayed { get; set; }
}


