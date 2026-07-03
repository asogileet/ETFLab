using Dapper;
using EtfLab.Core;
using EtfLab.Core.Models;
using System.Data;

namespace EtfLab.Infrastructure.Repositories;

public class BacktestRepository : IBacktestRepository
{
    private readonly IDbConnection _db;

    public BacktestRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task InsertRunAsync(
        Guid runId,
        Guid userId,
        string name,
        string symbolA,
        string symbolB,
        DateTime startDate,
        DateTime endDate)
    {
        const string sql = @"INSERT INTO BacktestRuns (Id, UserId, Name, SymbolA, SymbolB, StartDate, EndDate, CreatedAt)
VALUES (@Id, @UserId, @Name, @SymbolA, @SymbolB, @StartDate, @EndDate, GETDATE())";

        await _db.ExecuteAsync(sql, new
        {
            Id = runId,
            UserId = userId,
            Name = name,
            SymbolA = symbolA,
            SymbolB = symbolB,
            StartDate = startDate,
            EndDate = endDate
        });
    }

    public async Task InsertResultsAsync(Guid runId, IEnumerable<BacktestResult> results)
    {
        const string sql = @"INSERT INTO BacktestResults (Id, RunId, Date, Price0050, Price2x, Drawdown0050, Drawdown2x)
VALUES (@Id, @RunId, @Date, @Price0050, @Price2x, @Drawdown0050, @Drawdown2x)";

        var rows = results.Select(r => new
        {
            Id = Guid.NewGuid(),
            RunId = runId,
            Date = r.Date,
            Price0050 = r.Price0050,
            Price2x = r.Price2x,
            Drawdown0050 = r.Drawdown0050,
            Drawdown2x = r.Drawdown2x
        });

        await _db.ExecuteAsync(sql, rows);
    }

    public async Task<List<BacktestRun>> ListRunsAsync(Guid userId)
    {
        const string sql = @"SELECT Id, UserId, Name, SymbolA, SymbolB, StartDate, EndDate, CreatedAt
FROM BacktestRuns
WHERE UserId = @UserId
ORDER BY CreatedAt DESC";

        var rows = await _db.QueryAsync<BacktestRun>(sql, new { UserId = userId });
        return rows.ToList();
    }
}
