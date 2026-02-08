using Microsoft.Extensions.DependencyInjection;
using TSA.Application.Abstractions.Parsers;
using TSA.Infrastructure.Parsing.Parsers;

namespace TSA.Infrastructure.Parsing;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureParsing(this IServiceCollection collection)
    {
        collection.AddScoped<IFileParser, CsvParser>();
        
        return collection;
    }
}