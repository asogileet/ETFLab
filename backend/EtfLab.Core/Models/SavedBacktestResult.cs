namespace EtfLab.Core.Models;

public class SavedBacktestResult
{
    public Guid Id { get; set; }

    public Guid RunId { get; set; }

    public DateTime Date { get; set; }

    public decimal Price0050 { get; set; }

    public decimal Price2x { get; set; }

    public decimal Drawdown0050 { get; set; }

    public decimal Drawdown2x { get; set; }
}
