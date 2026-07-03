namespace EtfLab.Core.Strategies;

public class DcaStrategy : IStrategy
{
    public decimal MonthlyInvestment { get; set; } = 1000m;

    public decimal Apply(decimal currentPrice, decimal cash, decimal position)
    {
        if (currentPrice <= 0m)
        {
            return position;
        }

        var shares = MonthlyInvestment / currentPrice;
        return position + shares;
    }
}
