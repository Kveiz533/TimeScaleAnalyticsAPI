using TSA.Application.Contracts.Statistics.Models;
using TSA.Domain.ValueObjects;

namespace TSA.Application.Mapping;

public static class StatisticMappingExtension
{
    public static StatisticDto MapToDto(this Statistic results)
    {
        return new StatisticDto(
                TimeDelta: results.TimeDelta,
                FirstRunDate: results.FirstRunDate,
                AverageExecutionTime: results.AverageExecutionTime,
                AverageValue: results.AverageValue,
                MedianValue: results.MedianValue,
                MaxValue: results.MaxValue,
                MinValue: results.MinValue
            );
    }
}