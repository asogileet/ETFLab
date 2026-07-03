using EtfLab.Core.Models;

namespace EtfLab.Core;

public interface IBacktestRepository
{
    Task InsertRunAsync(
        Guid runId,
        Guid userId,
        string name,
        string symbolA,
        string symbolB,
        DateTime startDate,
        DateTime endDate);

    Task InsertResultsAsync(Guid runId, IEnumerable<BacktestResult> results);

    Task<List<BacktestRun>> ListRunsAsync(Guid userId);
}
