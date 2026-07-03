namespace EtfLab.Core.Strategies;

public interface IStrategy
{
    decimal Apply(decimal currentPrice, decimal cash, decimal position);
}
