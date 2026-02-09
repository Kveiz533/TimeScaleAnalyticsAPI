using TSA.Application.Contracts.Metrics.Models;
using TSA.Domain.ValueObjects;

namespace TSA.Application.Mapping;


public static class ValuesMappingExtension
{
    public static ValuesDto MapToDto(this IEnumerable<Metric> values)
    {
        return new ValuesDto(values.Select(metric => metric.MapToDto()));
    }
}