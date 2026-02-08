using TSA.Application.Contracts.Statistics.Operations;

namespace TSA.Application.Contracts.Statistics;

public interface IStatisticsService
{
    CalculateStatistics.Response CalculateStatistics(CalculateStatistics.Request request);
}