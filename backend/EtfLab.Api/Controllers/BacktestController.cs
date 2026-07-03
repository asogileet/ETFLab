using EtfLab.Api.Models;
using EtfLab.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EtfLab.Api.Controllers;

[ApiController]
[Route("api/backtest")]
public class BacktestController : ControllerBase
{
    private readonly BacktestService _service;
    private readonly IBacktestRepository _repository;

    public BacktestController(BacktestService service, IBacktestRepository repository)
    {
        _service = service;
        _repository = repository;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Run([FromBody] BacktestRunRequest request)
    {
        var symbolA = request.SymbolA.Trim().ToUpperInvariant();
        var symbolB = request.SymbolB.Trim().ToUpperInvariant();
        var startDate = request.StartDate.Date;
        var endDate = request.EndDate.Date;

        var result = _service.Run(request.Prices, request.Prices2x);

        var userIdClaim = User.FindFirst("uid")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var runId = Guid.NewGuid();
        await _repository.InsertRunAsync(
            runId,
            userId,
            request.Name,
            symbolA,
            symbolB,
            startDate,
            endDate);
        await _repository.InsertResultsAsync(runId, result.Results);

        return Ok(result);
    }

    [Authorize]
    [HttpGet("runs")]
    public async Task<IActionResult> ListRuns()
    {
        var userIdClaim = User.FindFirst("uid")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var runs = await _repository.ListRunsAsync(userId);
        return Ok(runs);
    }
}
