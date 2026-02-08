namespace TSA.Domain.ValueObjects.ResultTypes;

public abstract record BuildingResult
{
    private BuildingResult() {}

    public sealed record Success(Metric Metric) : BuildingResult;

    public sealed record Failure(string Error) : BuildingResult;
}