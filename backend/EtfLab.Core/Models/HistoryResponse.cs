namespace EtfLab.Core.Models;

public class HistoryResponse
{
    public string Symbol { get; set; } = string.Empty;

    public string Currency { get; set; } = "TWD";

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int Count { get; set; }

    public List<PriceData> Prices { get; set; } = new();
}
