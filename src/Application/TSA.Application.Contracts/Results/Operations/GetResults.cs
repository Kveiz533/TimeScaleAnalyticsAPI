using TSA.Application.Contracts.Results.Models;

namespace TSA.Application.Contracts.Results.Operations;


public static class GetResults
{
    public readonly record struct Request(
            string? FileName,
            DateTimeOffset? StartTimeFrom,
            DateTimeOffset? StartTimeTo,
            double? MinAverageValue,
            double? MaxAverageValue,
            double? MinAverageExecutionTime,
            double? MaxAverageExecutionTime 
        );

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(ResultsDto ResultsDto) : Response;

        public sealed record Failure(string Error) : Response;
    }
}