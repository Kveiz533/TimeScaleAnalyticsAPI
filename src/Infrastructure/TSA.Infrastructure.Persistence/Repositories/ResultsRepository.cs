using Microsoft.EntityFrameworkCore;
using TSA.Application.Abstractions.Queries;
using TSA.Application.Abstractions.Repositories;
using TSA.Domain.ValueObjects;
using TSA.Infrastructure.Persistence.Entities;
using TSA.Infrastructure.Persistence.FilterExtensions;
using TSA.Infrastructure.Persistence.Mapping;

namespace TSA.Infrastructure.Persistence.Repositories;

public sealed class ResultsRepository : IResultsRepository
{
    private readonly AppDbContext _context;

    public ResultsRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Statistic statistic, string fileName)
    {
        _context.Results.Add(statistic.ToEntity(fileName));
    }
    
    public async Task RemoveByFileNameAsync(string fileName, CancellationToken cancellationToken)
    {
        await _context.Results
            .FilterByFileName(fileName)
            .ExecuteDeleteAsync(cancellationToken); 
    }

    public async Task<IEnumerable<Statistic>> GetByFiltersAsync(ResultsQuery resultsQuery,
        CancellationToken cancellationToken)
    {
        var entities = await _context.Results
            .AsNoTracking()
            .FilterByFileName(resultsQuery.FileName)
            .FilterByStartTime(resultsQuery.StartTimeFrom, resultsQuery.StartTimeTo)
            .FilterByAverageValue(resultsQuery.MinAverageValue, resultsQuery.MaxAverageValue)
            .FilterByExecutionTime(resultsQuery.MinAverageExecutionTime, resultsQuery.MaxAverageExecutionTime)
            .ToListAsync(cancellationToken);


        return entities.Select(entity => entity.ToDomain());
    }
}