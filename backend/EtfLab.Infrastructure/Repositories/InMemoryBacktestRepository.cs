using EtfLab.Core;
using EtfLab.Core.Models;

namespace EtfLab.Infrastructure.Repositories;

public class InMemoryBacktestRepository : IBacktestRepository
{
    private static readonly List<BacktestRun> Runs = new();

    public Task InsertRunAsync(
        Guid runId,
        Guid userId,
        string name,
        string symbolA,
        string symbolB,
        DateTime startDate,
        DateTime endDate)
    {
        Runs.Add(new BacktestRun
        {
            Id = runId,
            UserId = userId,
            Name = name,
            SymbolA = symbolA,
            SymbolB = symbolB,
            StartDate = startDate,
            EndDate = endDate,
            CreatedAt = DateTime.UtcNow
        });

        return Task.CompletedTask;
    }

    public Task InsertResultsAsync(Guid runId, IEnumerable<BacktestResult> results)
    {
        return Task.CompletedTask;
    }

    public Task<List<BacktestRun>> ListRunsAsync(Guid userId)
    {
        var list = Runs
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        return Task.FromResult(list);
    }
}
