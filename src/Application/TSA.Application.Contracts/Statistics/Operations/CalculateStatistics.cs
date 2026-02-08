using TSA.Domain.ValueObjects;

namespace TSA.Application.Contracts.Statistics.Operations;


public static class CalculateStatistics
{
    public readonly record struct Request(IEnumerable<Metric> Metrics);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(Statistic Statistic) : Response;

        public sealed record Failure(string Error) : Response;
    }
}