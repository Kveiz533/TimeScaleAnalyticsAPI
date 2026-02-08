using Microsoft.Extensions.Options;
using TSA.Application.Abstractions;
using TSA.Application.Abstractions.Queries;
using TSA.Application.Contracts.Metrics;
using TSA.Application.Contracts.Metrics.Operations;
using TSA.Application.Contracts.Options;
using TSA.Application.Mapping;

namespace TSA.Application.Services;

public sealed class MetricsService : IMetricsService
{
    private readonly IPersistenceContext _context;
    private readonly MetricsOptions _options;

    
    public MetricsService(IPersistenceContext context, IOptions<MetricsOptions> options)
    {
        _context = context;
        _options = options.Value;
    }
    
    public async Task<GetLatestMetrics.Response> GetLatestMetricsAsync(GetLatestMetrics.Request request, CancellationToken cancellationToken)
    {
        var fileName = request.FileName;

        var resultsQuery = new ValuesQuery.Builder()
            .WithFileName(fileName)
            .WithLatestMetricsLimit(_options.LatestMetricsLimit)
            .Build();
        
        var values = await _context.ValuesRepository
            .GetLatestMetricsAsync(resultsQuery, cancellationToken);
        
        return new GetLatestMetrics.Response.Success(values.MapToDto());
    }
}