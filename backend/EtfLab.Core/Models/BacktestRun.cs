namespace EtfLab.Core.Models;

public class BacktestRun
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SymbolA { get; set; } = string.Empty;

    public string SymbolB { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public DateTime CreatedAt { get; set; }
}
