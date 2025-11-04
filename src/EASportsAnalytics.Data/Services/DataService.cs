using EASportsAnalytics.Data.Models;
using System.Collections.Concurrent;

namespace EASportsAnalytics.Data.Services;

public interface IDataService
{
    Task<List<Player>> GetPlayersAsync();
    Task<List<TeamPerformance>> GetTeamPerformanceAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<List<MetricDefinition>> GetMetricsAsync();
    Task<List<BacktestResult>> GetBacktestResultsAsync();
    Task<BacktestResult> RunBacktestAsync(string strategyName, DateTime startDate, DateTime endDate, Dictionary<string, object> parameters);
    Task<MetricDefinition> CreateMetricAsync(MetricDefinition metric);
}

public class DataService : IDataService
{
    private readonly List<Player> _players;
    private readonly List<TeamPerformance> _teamPerformance;
    private readonly List<MetricDefinition> _metrics;
    private readonly List<BacktestResult> _backtestResults;
    private readonly Random _random = new();

    public DataService()
    {
        _players = GenerateSamplePlayers();
        _teamPerformance = GenerateSampleTeamPerformance();
        _metrics = GenerateSampleMetrics();
        _backtestResults = new List<BacktestResult>();
    }

    public Task<List<Player>> GetPlayersAsync()
    {
        return Task.FromResult(_players);
    }

    public Task<List<TeamPerformance>> GetTeamPerformanceAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var results = _teamPerformance;
        
        if (startDate.HasValue)
            results = results.Where(t => t.MatchDate >= startDate.Value).ToList();
        
        if (endDate.HasValue)
            results = results.Where(t => t.MatchDate <= endDate.Value).ToList();

        return Task.FromResult(results);
    }

    public Task<List<MetricDefinition>> GetMetricsAsync()
    {
        return Task.FromResult(_metrics);
    }

    public Task<List<BacktestResult>> GetBacktestResultsAsync()
    {
        return Task.FromResult(_backtestResults);
    }

    public async Task<BacktestResult> RunBacktestAsync(string strategyName, DateTime startDate, DateTime endDate, Dictionary<string, object> parameters)
    {
        // Simulate backtest calculation
        await Task.Delay(500); // Simulate processing time

        var matches = _teamPerformance
            .Where(t => t.MatchDate >= startDate && t.MatchDate <= endDate)
            .OrderBy(t => t.MatchDate)
            .ToList();

        var wins = matches.Count(m => m.Result == "Win");
        var draws = matches.Count(m => m.Result == "Draw");
        var losses = matches.Count(m => m.Result == "Loss");
        var totalMatches = matches.Count;
        var winRate = totalMatches > 0 ? (decimal)wins / totalMatches * 100 : 0;

        // Calculate cumulative returns based on match results
        var periods = new List<BacktestPeriod>();
        decimal cumulativeReturn = 100;
        var matchesByDate = matches.GroupBy(m => m.MatchDate.Date).OrderBy(g => g.Key);

        foreach (var matchGroup in matchesByDate)
        {
            var periodReturn = 0m;
            foreach (var match in matchGroup)
            {
                if (match.Result == "Win")
                    periodReturn += 2.5m;
                else if (match.Result == "Draw")
                    periodReturn += 0.5m;
                else
                    periodReturn -= 1.5m;
            }

            cumulativeReturn += periodReturn;
            periods.Add(new BacktestPeriod
            {
                Date = matchGroup.Key,
                CumulativeReturn = cumulativeReturn,
                PeriodReturn = periodReturn,
                MatchesPlayed = matchGroup.Count()
            });
        }

        var totalReturn = cumulativeReturn - 100;

        var result = new BacktestResult
        {
            Id = _backtestResults.Count + 1,
            StrategyName = strategyName,
            StartDate = startDate,
            EndDate = endDate,
            TotalReturn = totalReturn,
            WinRate = winRate,
            TotalMatches = totalMatches,
            Wins = wins,
            Draws = draws,
            Losses = losses,
            Periods = periods,
            CreatedDate = DateTime.Now
        };

        _backtestResults.Add(result);
        return result;
    }

    public Task<MetricDefinition> CreateMetricAsync(MetricDefinition metric)
    {
        metric.Id = _metrics.Count + 1;
        metric.CreatedDate = DateTime.Now;
        metric.IsActive = true;
        _metrics.Add(metric);
        return Task.FromResult(metric);
    }

    private List<Player> GenerateSamplePlayers()
    {
        var teams = new[] { "Manchester United", "Real Madrid", "Barcelona", "Bayern Munich", "Liverpool", "PSG", "Juventus", "Chelsea" };
        var positions = new[] { "GK", "DEF", "MID", "FWD" };
        var nationalities = new[] { "England", "Spain", "France", "Germany", "Brazil", "Argentina", "Portugal", "Italy" };

        return Enumerable.Range(1, 50).Select(i => new Player
        {
            Id = i,
            Name = $"Player {i}",
            Position = positions[_random.Next(positions.Length)],
            Team = teams[_random.Next(teams.Length)],
            OverallRating = _random.Next(70, 95),
            Pace = _random.Next(60, 99),
            Shooting = _random.Next(50, 99),
            Passing = _random.Next(60, 99),
            Dribbling = _random.Next(60, 99),
            Defending = _random.Next(40, 99),
            Physicality = _random.Next(60, 99),
            MarketValue = _random.Next(5, 150) * 1000000m,
            Age = _random.Next(18, 35),
            Nationality = nationalities[_random.Next(nationalities.Length)]
        }).ToList();
    }

    private List<TeamPerformance> GenerateSampleTeamPerformance()
    {
        var teams = new[] { "Manchester United", "Real Madrid", "Barcelona", "Bayern Munich", "Liverpool", "PSG" };
        var results = new[] { "Win", "Draw", "Loss" };
        var performance = new List<TeamPerformance>();

        var startDate = DateTime.Now.AddMonths(-6);
        var currentDate = startDate;

        while (currentDate <= DateTime.Now)
        {
            foreach (var team in teams)
            {
                var opponent = teams.Where(t => t != team).OrderBy(x => _random.Next()).First();
                var result = results[_random.Next(results.Length)];

                performance.Add(new TeamPerformance
                {
                    Id = performance.Count + 1,
                    TeamName = team,
                    MatchDate = currentDate,
                    GoalsScored = result == "Win" ? _random.Next(2, 5) : result == "Draw" ? _random.Next(1, 2) : _random.Next(0, 1),
                    GoalsConceded = result == "Loss" ? _random.Next(2, 4) : result == "Draw" ? _random.Next(1, 2) : _random.Next(0, 1),
                    Possession = _random.Next(40, 70),
                    ShotsOnTarget = _random.Next(3, 12),
                    PassAccuracy = _random.Next(75, 95),
                    Tackles = _random.Next(10, 25),
                    Interceptions = _random.Next(5, 15),
                    Opponent = opponent,
                    Result = result,
                    ExpectedGoals = (decimal)_random.NextDouble() * 3,
                    ExpectedGoalsAgainst = (decimal)_random.NextDouble() * 2
                });
            }
            currentDate = currentDate.AddDays(7);
        }

        return performance.OrderBy(p => p.MatchDate).ToList();
    }

    private List<MetricDefinition> GenerateSampleMetrics()
    {
        return new List<MetricDefinition>
        {
            new() { Id = 1, Name = "Goals per Match", Description = "Average goals scored per match", Formula = "GoalsScored / MatchesPlayed", Category = "Offensive", CreatedDate = DateTime.Now.AddDays(-30), IsActive = true },
            new() { Id = 2, Name = "Expected Goals Difference", Description = "Difference between xG and xGA", Formula = "ExpectedGoals - ExpectedGoalsAgainst", Category = "Performance", CreatedDate = DateTime.Now.AddDays(-25), IsActive = true },
            new() { Id = 3, Name = "Pass Accuracy Rate", Description = "Percentage of successful passes", Formula = "PassAccuracy", Category = "Performance", CreatedDate = DateTime.Now.AddDays(-20), IsActive = true },
            new() { Id = 4, Name = "Defensive Efficiency", Description = "Interceptions and tackles per match", Formula = "(Interceptions + Tackles) / MatchesPlayed", Category = "Defensive", CreatedDate = DateTime.Now.AddDays(-15), IsActive = true },
            new() { Id = 5, Name = "Possession Dominance", Description = "Average possession percentage", Formula = "AVG(Possession)", Category = "Performance", CreatedDate = DateTime.Now.AddDays(-10), IsActive = true }
        };
    }
}


