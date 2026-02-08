using Microsoft.Extensions.DependencyInjection;
using TSA.Application.Contracts.Files;
using TSA.Application.Contracts.Metrics;
using TSA.Application.Contracts.Results;
using TSA.Application.Contracts.Statistics;
using TSA.Application.Services;

namespace TSA.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<IStatisticsService, StatisticsService>();
        collection.AddScoped<IResultsService, ResultsService>();
        collection.AddScoped<IMetricsService, MetricsService>();
        collection.AddScoped<IFilesService, FilesService>();

        return collection;
    }
}
