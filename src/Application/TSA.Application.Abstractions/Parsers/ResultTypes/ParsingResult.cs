using TSA.Domain.ValueObjects;

namespace TSA.Application.Abstractions.Parsers.ResultTypes;

public abstract record ParsingResult
{
    private ParsingResult() {}

    public sealed record Success(IEnumerable<Metric> Metrics) : ParsingResult;

    public sealed record Failure(string Error) : ParsingResult;
}