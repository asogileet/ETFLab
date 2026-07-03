using System.Text.Json;
using EtfLab.Core.Models;

namespace EtfLab.Api.Services;

public class MarketService
{
    private readonly HttpClient _httpClient;

    public MarketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetPriceAsync(string symbol)
    {
        var url = $"https://query1.finance.yahoo.com/v7/finance/quote?symbols={symbol}";
        var json = await _httpClient.GetStringAsync(url);

        using var doc = JsonDocument.Parse(json);
        var result = doc.RootElement
            .GetProperty("quoteResponse")
            .GetProperty("result");

        if (result.GetArrayLength() == 0)
        {
            return 0m;
        }

        var price = result[0].GetProperty("regularMarketPrice").GetDecimal();
        return price;
    }

    public async Task<List<PriceData>> GetHistoryAsync(string symbol, DateTime startDate, DateTime endDate)
    {
        var response = await GetHistoryWithCurrencyAsync(symbol, startDate, endDate);
        return response.Prices;
    }

    public async Task<HistoryResponse> GetHistoryWithCurrencyAsync(string symbol, DateTime startDate, DateTime endDate)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("End date must be greater than or equal to start date.");
        }

        var period1 = new DateTimeOffset(startDate.Date, TimeSpan.Zero).ToUnixTimeSeconds();
        var period2 = new DateTimeOffset(endDate.Date.AddDays(1), TimeSpan.Zero).ToUnixTimeSeconds();
        var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{Uri.EscapeDataString(symbol)}?period1={period1}&period2={period2}&interval=1d&includeAdjustedClose=true&events=history";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/134.0.0.0 Safari/537.36");
        request.Headers.TryAddWithoutValidation("Accept", "application/json,text/plain,*/*");
        request.Headers.TryAddWithoutValidation("Accept-Language", "en-US,en;q=0.9,zh-TW;q=0.8");
        request.Headers.Referrer = new Uri("https://finance.yahoo.com/");

        using var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Yahoo Finance history request failed with status {(int)response.StatusCode} ({response.ReasonPhrase}).");
        }

        var json = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);
        var result = doc.RootElement
            .GetProperty("chart")
            .GetProperty("result")[0];

        var meta = result.GetProperty("meta");
        var currency = meta.GetProperty("currency").GetString() ?? "TWD";

        var timestamps = result.GetProperty("timestamp").EnumerateArray().ToArray();
        var closes = result
            .GetProperty("indicators")
            .GetProperty("quote")[0]
            .GetProperty("close")
            .EnumerateArray()
            .ToArray();

        var prices = new List<PriceData>();

        for (var i = 0; i < timestamps.Length && i < closes.Length; i++)
        {
            var closeNode = closes[i];
            if (closeNode.ValueKind == JsonValueKind.Null)
            {
                continue;
            }

            var unixTime = timestamps[i].GetInt64();
            var close = closeNode.GetDecimal();
            prices.Add(new PriceData
            {
                Date = DateTimeOffset.FromUnixTimeSeconds(unixTime).UtcDateTime.Date,
                Close = close
            });
        }

        return new HistoryResponse
        {
            Symbol = symbol,
            Currency = currency,
            StartDate = startDate.Date,
            EndDate = endDate.Date,
            Count = prices.Count,
            Prices = prices
        };
    }
}
