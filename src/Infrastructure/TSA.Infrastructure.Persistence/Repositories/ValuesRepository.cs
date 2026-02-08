using Microsoft.EntityFrameworkCore;
using TSA.Application.Abstractions.Queries;
using TSA.Application.Abstractions.Repositories;
using TSA.Domain.ValueObjects;
using TSA.Infrastructure.Persistence.Entities;
using TSA.Infrastructure.Persistence.FilterExtensions;
using TSA.Infrastructure.Persistence.Mapping;

namespace TSA.Infrastructure.Persistence.Repositories;

public sealed class ValuesRepository : IValuesRepository
{
    private readonly AppDbContext _context;

    public ValuesRepository(AppDbContext context)
    {
        _context = context;
    }

    public void AddRange(IEnumerable<Metric> metrics, string fileName)
    {
        var metricEntities = metrics.Select(metric => metric.ToEntity(fileName)).ToList();
        _context.Values.AddRange(metricEntities);
    }

    public async Task RemoveByFileNameAsync(string fileName, CancellationToken cancellationToken)
    {
        await _context.Values
            .FilterByFileName(fileName)
            .ExecuteDeleteAsync(cancellationToken); 
    }

    public async Task<IEnumerable<Metric>> GetLatestMetricsAsync(ValuesQuery query, CancellationToken cancellationToken)
    {
        var fileName = query.FileName;

        var metricEntities = await _context.Values
            .AsNoTracking()
            .FilterByFileName(fileName)
            .OrderByDescending(metricEntity => metricEntity.Date)
            .Take(query.LatestMetricsLimit)
            .ToListAsync(cancellationToken);
        
        return metricEntities.Select(metricEntity => metricEntity.ToDomain());
    }
}