namespace EtfLab.Core.Models;

public class BacktestRunResponse
{
    public required List<BacktestResult> Results { get; set; }

    public required BacktestSummary Summary { get; set; }
}
