using Microsoft.Extensions.DependencyInjection;
using TSA.Application.Abstractions;
using TSA.Application.Abstractions.Repositories;
using TSA.Infrastructure.Persistence.Repositories;

namespace TSA.Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection collection)
    {
        collection.AddScoped<IValuesRepository, ValuesRepository>();
        collection.AddScoped<IResultsRepository, ResultsRepository>();
        
        collection.AddScoped<IPersistenceContext, PersistenceContext>();
        
        return collection;
    }
}
