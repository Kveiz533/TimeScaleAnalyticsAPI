using TSA.Application.Contracts.Metrics.Model;
using TSA.Domain.ValueObjects;

namespace TSA.Application.Mapping;

public static class MetricMappingExtension
{
    public static MetricsDto MapToDto(this Metric metric)
    {
        return new MetricsDto(
            Date: metric.Date,
            ExecutionTime: metric.ExecutionTime,
            Value: metric.Value
        );
    }
}