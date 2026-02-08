using Microsoft.EntityFrameworkCore.Storage;
using TSA.Application.Abstractions;
using TSA.Application.Abstractions.Repositories;

namespace TSA.Infrastructure.Persistence;

public sealed class PersistenceContext : IPersistenceContext
{
    private readonly AppDbContext _db;
    
    public PersistenceContext(
        AppDbContext db, 
        IValuesRepository valuesRepository, 
        IResultsRepository resultsRepository)
    {
        _db = db;
        ValuesRepository = valuesRepository;
        ResultsRepository = resultsRepository;
    }
    
    public IValuesRepository ValuesRepository { get; }
    public IResultsRepository ResultsRepository { get; }
    
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) 
        => _db.SaveChangesAsync(cancellationToken);
    
    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        return await _db.Database.BeginTransactionAsync(cancellationToken);
    }
}