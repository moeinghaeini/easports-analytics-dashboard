using MudBlazor;

namespace EASportsAnalytics.Shared.Models;

public class ChartOptions
{
    public int YAxisTicks { get; set; } = 5;
    public int XAxisTicks { get; set; } = 10;
    public string[] ChartPalette { get; set; } = Array.Empty<string>();
}


