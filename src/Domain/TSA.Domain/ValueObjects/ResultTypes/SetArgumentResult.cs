using TSA.Domain.ValueObjects.Builders;

namespace TSA.Domain.ValueObjects.ResultTypes;

public abstract record SetArgumentResult
{
    private SetArgumentResult() {}

    public sealed record Success(MetricBuilder Builder) : SetArgumentResult;

    public sealed record Failure(string Error) : SetArgumentResult;
}