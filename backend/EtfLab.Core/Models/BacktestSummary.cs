namespace EtfLab.Core.Models;

public class BacktestSummary
{
    public decimal CumulativeReturn0050 { get; set; }

    public decimal CumulativeReturn2x { get; set; }

    public decimal MaxDrawdown0050 { get; set; }

    public decimal MaxDrawdown2x { get; set; }

    public decimal Volatility0050 { get; set; }

    public decimal Volatility2x { get; set; }
}
