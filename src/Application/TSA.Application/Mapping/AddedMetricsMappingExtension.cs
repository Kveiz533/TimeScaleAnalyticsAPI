using TSA.Application.Contracts.Files.Models;
using TSA.Domain.ValueObjects;

namespace TSA.Application.Mapping;

public static class AddedMetricsMappingExtension
{
    public static AddedMetricsDto MapAddedMetricsToDto(this IEnumerable<Metric> metrics)
    {
        return new AddedMetricsDto(metrics.Count());
    }
}