using TSA.Application.Contracts.Statistics;
using TSA.Application.Contracts.Statistics.Operations;
using TSA.Domain.Extensions;
using TSA.Domain.ValueObjects;

namespace TSA.Application.Services;

public sealed class StatisticsService : IStatisticsService
{
    public CalculateStatistics.Response CalculateStatistics(CalculateStatistics.Request request)
    {
        var list = request.Metrics.ToList();
        
        if (list.Count == 0)
        {
            return new CalculateStatistics.Response.Failure("No metrics provided for statistics calculation.");
        }

        var dates = list.Select(metric => metric.Date).ToList();
        var values = list.Select(metric => metric.Value).ToList();
        
        var minDate = dates.Min();
        var maxDate = dates.Max();
        
        var statistic = new Statistic(
            timeDelta: (maxDate - minDate).TotalSeconds,
            firstRunDate: minDate,
            averageExecutionTime: list.Average(m => m.ExecutionTime),
            averageValue: values.Average(),
            medianValue: values.GetMedian(),
            maxValue: values.Max(),
            minValue: values.Min()
        );

        return new CalculateStatistics.Response.Success(statistic);
    }
}