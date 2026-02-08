using TSA.Domain.ValueObjects;
using ValuesQuery = TSA.Application.Abstractions.Queries.ValuesQuery;

namespace TSA.Application.Abstractions.Repositories;

public interface IValuesRepository
{
    void AddRange(IEnumerable<Metric> metrics, string fileName);

    public Task RemoveByFileNameAsync(string fileName, CancellationToken cancellationToken);
    
    Task<IEnumerable<Metric>> GetLatestMetricsAsync(ValuesQuery query, CancellationToken cancellationToken);
}