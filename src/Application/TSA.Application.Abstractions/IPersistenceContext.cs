using Microsoft.EntityFrameworkCore.Storage;
using TSA.Application.Abstractions.Repositories;

namespace TSA.Application.Abstractions;

public interface IPersistenceContext
{
    IValuesRepository ValuesRepository { get; }
    
    IResultsRepository ResultsRepository { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken); 
    
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}