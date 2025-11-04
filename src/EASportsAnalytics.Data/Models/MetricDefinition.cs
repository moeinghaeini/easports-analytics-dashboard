namespace EASportsAnalytics.Data.Models;

public class MetricDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Formula { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Offensive, Defensive, Performance, etc.
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }
}


