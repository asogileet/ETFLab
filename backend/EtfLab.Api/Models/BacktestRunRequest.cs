using EtfLab.Core.Models;

namespace EtfLab.Api.Models;

public class BacktestRunRequest
{
    public string Name { get; set; } = "Run";

    public string Strategy { get; set; } = "none";

    public string SymbolA { get; set; } = "0050.TW";

    public string SymbolB { get; set; } = "00631L.TW";

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public List<PriceData> Prices { get; set; } = new();

    public List<PriceData> Prices2x { get; set; } = new();
}
