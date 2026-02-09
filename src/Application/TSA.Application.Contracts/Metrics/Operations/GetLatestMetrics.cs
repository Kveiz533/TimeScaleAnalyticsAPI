using TSA.Application.Contracts.Metrics.Models;

namespace TSA.Application.Contracts.Metrics.Operations;


public static class GetLatestMetrics
{
    public readonly record struct Request(string FileName);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(ValuesDto ValuesDto) : Response;

        public sealed record Failure(string Error) : Response;
    }
}