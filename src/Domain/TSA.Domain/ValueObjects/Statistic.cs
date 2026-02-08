namespace TSA.Domain.ValueObjects;

public sealed record Statistic
{
    public double TimeDelta { get; } 
    
    public DateTimeOffset FirstRunDate { get; }
    
    public double AverageExecutionTime { get; } 
    
    public double AverageValue { get; } 
    
    public double MedianValue { get; } 
    
    public double MaxValue { get; } 
    
    public double MinValue { get; } 
    
    public Statistic(
        double timeDelta,
        DateTimeOffset firstRunDate,
        double averageExecutionTime,
        double averageValue,
        double medianValue,
        double maxValue,
        double minValue)
    {
        TimeDelta = timeDelta;
        FirstRunDate = firstRunDate;
        AverageExecutionTime = averageExecutionTime;
        AverageValue = averageValue;
        MedianValue = medianValue;
        MaxValue = maxValue;
        MinValue = minValue;
    }
}