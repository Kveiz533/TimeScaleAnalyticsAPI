namespace TSA.Domain.ValueObjects;

public sealed record Metric
{
    public DateTimeOffset Date { get; }
    public double ExecutionTime { get; }
    public double Value { get; }

    public Metric(DateTimeOffset date, double executionTime, double value)
    {
        Date = date;
        ExecutionTime = executionTime;
        Value = value;
    }
}