using TSA.Application.Contracts.Metrics.Operations;

namespace TSA.Application.Contracts.Metrics;

public interface IMetricsService
{
    Task<GetLatestMetrics.Response> GetLatestMetricsAsync(GetLatestMetrics.Request request, CancellationToken cancellationToken);
}
