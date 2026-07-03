using EtfLab.Core.Models;

namespace EtfLab.Core;

public class BacktestService
{
    public BacktestRunResponse Run(List<PriceData> prices)
    {
        return Run(prices, null);
    }

    public BacktestRunResponse Run(List<PriceData> prices, List<PriceData>? prices2x)
    {
        if (prices2x is { Count: > 1 })
        {
            return RunAligned(prices, prices2x);
        }

        if (prices.Count < 2)
        {
            return new BacktestRunResponse
            {
                Results = new List<BacktestResult>(),
                Summary = new BacktestSummary()
            };
        }

        var sortedPrices = prices.OrderBy(p => p.Date).ToList();
        var results = new List<BacktestResult>();
        var dailyReturns0050 = new List<decimal>();
        var dailyReturns2x = new List<decimal>();

        decimal price0050 = 100m;
        decimal price2x = 100m;

        decimal peak0050 = 100m;
        decimal peak2x = 100m;

        decimal maxDrawdown0050 = 0m;
        decimal maxDrawdown2x = 0m;

        for (var i = 1; i < sortedPrices.Count; i++)
        {
            var prev = sortedPrices[i - 1].Close;
            var curr = sortedPrices[i].Close;

            if (prev == 0m)
            {
                continue;
            }

            var dailyReturn = (curr - prev) / prev;

            price0050 *= 1m + dailyReturn;
            price2x *= 1m + (dailyReturn * 2m);

            peak0050 = Math.Max(peak0050, price0050);
            peak2x = Math.Max(peak2x, price2x);

            var drawdown0050 = (price0050 - peak0050) / peak0050;
            var drawdown2x = (price2x - peak2x) / peak2x;

            maxDrawdown0050 = Math.Min(maxDrawdown0050, drawdown0050);
            maxDrawdown2x = Math.Min(maxDrawdown2x, drawdown2x);

            dailyReturns0050.Add(dailyReturn);
            dailyReturns2x.Add(dailyReturn * 2m);

            results.Add(new BacktestResult
            {
                Date = sortedPrices[i].Date,
                Price0050 = decimal.Round(price0050, 6),
                Price2x = decimal.Round(price2x, 6),
                Drawdown0050 = decimal.Round(drawdown0050, 6),
                Drawdown2x = decimal.Round(drawdown2x, 6)
            });
        }

        var summary = new BacktestSummary
        {
            CumulativeReturn0050 = decimal.Round((price0050 / 100m) - 1m, 6),
            CumulativeReturn2x = decimal.Round((price2x / 100m) - 1m, 6),
            MaxDrawdown0050 = decimal.Round(maxDrawdown0050, 6),
            MaxDrawdown2x = decimal.Round(maxDrawdown2x, 6),
            Volatility0050 = decimal.Round(CalculateVolatility(dailyReturns0050), 6),
            Volatility2x = decimal.Round(CalculateVolatility(dailyReturns2x), 6)
        };

        return new BacktestRunResponse
        {
            Results = results,
            Summary = summary
        };
    }

    private static BacktestRunResponse RunAligned(List<PriceData> prices0050, List<PriceData> prices2x)
    {
        var series0050 = prices0050
            .Where(x => x.Close > 0m)
            .GroupBy(x => x.Date.Date)
            .ToDictionary(x => x.Key, x => x.OrderByDescending(p => p.Date).First().Close);

        var series2x = prices2x
            .Where(x => x.Close > 0m)
            .GroupBy(x => x.Date.Date)
            .ToDictionary(x => x.Key, x => x.OrderByDescending(p => p.Date).First().Close);

        var commonDates = series0050.Keys
            .Intersect(series2x.Keys)
            .OrderBy(x => x)
            .ToList();

        if (commonDates.Count < 2)
        {
            return new BacktestRunResponse
            {
                Results = new List<BacktestResult>(),
                Summary = new BacktestSummary()
            };
        }

        var base0050 = series0050[commonDates[0]];
        var base2x = series2x[commonDates[0]];
        decimal peak0050 = 100m;
        decimal peak2x = 100m;
        decimal maxDrawdown0050 = 0m;
        decimal maxDrawdown2x = 0m;
        var dailyReturns0050 = new List<decimal>();
        var dailyReturns2x = new List<decimal>();
        var results = new List<BacktestResult>();

        for (var i = 0; i < commonDates.Count; i++)
        {
            var date = commonDates[i];
            var close0050 = series0050[date];
            var close2x = series2x[date];
            var normalized0050 = (close0050 / base0050) * 100m;
            var normalized2x = (close2x / base2x) * 100m;

            peak0050 = Math.Max(peak0050, normalized0050);
            peak2x = Math.Max(peak2x, normalized2x);

            var drawdown0050 = (normalized0050 - peak0050) / peak0050;
            var drawdown2x = (normalized2x - peak2x) / peak2x;
            maxDrawdown0050 = Math.Min(maxDrawdown0050, drawdown0050);
            maxDrawdown2x = Math.Min(maxDrawdown2x, drawdown2x);

            if (i > 0)
            {
                var prevDate = commonDates[i - 1];
                dailyReturns0050.Add((close0050 - series0050[prevDate]) / series0050[prevDate]);
                dailyReturns2x.Add((close2x - series2x[prevDate]) / series2x[prevDate]);
            }

            results.Add(new BacktestResult
            {
                Date = date,
                Price0050 = decimal.Round(normalized0050, 6),
                Price2x = decimal.Round(normalized2x, 6),
                Drawdown0050 = decimal.Round(drawdown0050, 6),
                Drawdown2x = decimal.Round(drawdown2x, 6)
            });
        }

        return new BacktestRunResponse
        {
            Results = results,
            Summary = new BacktestSummary
            {
                CumulativeReturn0050 = decimal.Round((results[^1].Price0050 / 100m) - 1m, 6),
                CumulativeReturn2x = decimal.Round((results[^1].Price2x / 100m) - 1m, 6),
                MaxDrawdown0050 = decimal.Round(maxDrawdown0050, 6),
                MaxDrawdown2x = decimal.Round(maxDrawdown2x, 6),
                Volatility0050 = decimal.Round(CalculateVolatility(dailyReturns0050), 6),
                Volatility2x = decimal.Round(CalculateVolatility(dailyReturns2x), 6)
            }
        };
    }

    private static decimal CalculateVolatility(List<decimal> returns)
    {
        if (returns.Count == 0)
        {
            return 0m;
        }

        var avg = returns.Average();
        var variance = returns.Select(r => (r - avg) * (r - avg)).Average();
        return (decimal)Math.Sqrt((double)variance);
    }
}
