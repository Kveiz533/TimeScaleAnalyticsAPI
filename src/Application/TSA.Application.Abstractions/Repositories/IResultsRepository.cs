using TSA.Application.Abstractions.Queries;
using TSA.Domain.ValueObjects;

namespace TSA.Application.Abstractions.Repositories;

public interface IResultsRepository
{
    public void Add(Statistic statistic, string fileName);
    
    public Task RemoveByFileNameAsync(string fileName, CancellationToken cancellationToken);
    
    public Task<IEnumerable<Statistic>> GetByFiltersAsync(ResultsQuery resultsQuery, CancellationToken cancellationToken);
}
