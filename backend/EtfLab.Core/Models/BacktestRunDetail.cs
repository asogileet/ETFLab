namespace EtfLab.Core.Models;

public class BacktestRunDetail
{
    public required BacktestRun Run { get; set; }

    public required List<SavedBacktestResult> Results { get; set; }
}
