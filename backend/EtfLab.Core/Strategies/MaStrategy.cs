namespace EtfLab.Core.Strategies;

public class MaStrategy : IStrategy
{
    public decimal Apply(decimal currentPrice, decimal cash, decimal position)
    {
        return position;
    }
}
