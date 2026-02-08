namespace TSA.Application.Contracts.Statistics.Models;

public sealed record StatisticDto(
    double TimeDelta,
    DateTimeOffset FirstRunDate,
    double AverageExecutionTime,
    double AverageValue,
    double MedianValue,
    double MaxValue,
    double MinValue
    );