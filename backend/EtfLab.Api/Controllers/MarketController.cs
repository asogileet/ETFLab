using EtfLab.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EtfLab.Api.Controllers;

[ApiController]
[Route("api/market")]
public class MarketController : ControllerBase
{
    private readonly MarketService _marketService;

    public MarketController(MarketService marketService)
    {
        _marketService = marketService;
    }

    [HttpGet("quote/{symbol}")]
    public async Task<IActionResult> Quote([FromRoute] string symbol)
    {
        var price = await _marketService.GetPriceAsync(symbol);
        return Ok(new { symbol, price });
    }

    [HttpGet("history/{symbol}")]
    public async Task<IActionResult> History(
        [FromRoute] string symbol,
        [FromQuery] DateTime? start,
        [FromQuery] DateTime? end)
    {
        var startDate = start?.Date ?? DateTime.UtcNow.Date.AddYears(-2);
        var endDate = end?.Date ?? DateTime.UtcNow.Date;
        var result = await _marketService.GetHistoryWithCurrencyAsync(symbol, startDate, endDate);

        return Ok(result);
    }
}
