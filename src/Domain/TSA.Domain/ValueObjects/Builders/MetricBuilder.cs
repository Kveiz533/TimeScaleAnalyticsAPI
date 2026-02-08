using System.Globalization;
using TSA.Domain.ValueObjects.ResultTypes;

namespace TSA.Domain.ValueObjects.Builders;

public sealed class MetricBuilder
{
    private const string DateFormat = "yyyy-MM-ddTHH-mm-ss.ffff'Z'";
    
    private static readonly DateTimeOffset MinAllowedDate = 
        new DateTimeOffset(
            year: 2000,
            month: 1,
            day: 1,
            hour: 0, 
            minute: 0, 
            second: 0, 
            offset: TimeSpan.Zero);
    
    private DateTimeOffset? _date;
    private double? _executionTime;
    private double? _value;
    
    public SetArgumentResult WithDate(string date)
    {
        if (!DateTimeOffset.TryParseExact(
                date, 
                DateFormat, 
                CultureInfo.InvariantCulture, 
                DateTimeStyles.AssumeUniversal, 
                out var result))
        {
            return new SetArgumentResult.Failure("Wrong date format");
        }
        
        
        if (result < MinAllowedDate)
        {
            return new SetArgumentResult.Failure("Date cannot be less than 01.01.2000");
        }
        
        if (result > DateTimeOffset.UtcNow)
        {
            return new SetArgumentResult.Failure("Date cannot be in the future");
        }

        _date = result;
        return new SetArgumentResult.Success(this);
    }
    
    public SetArgumentResult WithExecutionTime(string executionTime)
    {
        if (!double.TryParse(executionTime, CultureInfo.InvariantCulture, out var result)) {
            return new SetArgumentResult.Failure("ExecutionTime must be a number");
        }
    
        if (result < 0)
        {
            return new SetArgumentResult.Failure("ExecutionTime cannot be negative");
        }

        _executionTime = result;
        return new SetArgumentResult.Success(this);
    }
    
    public SetArgumentResult WithValue(string value)
    {
        if (!double.TryParse(value, CultureInfo.InvariantCulture, out var result))
        {
            return new SetArgumentResult.Failure("Value must be a number");
        }
        
        if (result < 0)
        {
            return new SetArgumentResult.Failure("Value cannot be negative");
        }
        
        _value = result;
        return new SetArgumentResult.Success(this);
    }

    public MetricBuilder Reset()
    {
        _date = null;
        _executionTime = null;
        _value = null;
        
        return this;
    }

    public BuildingResult Build()
    {
        if (_date is null)
        {
            return new BuildingResult.Failure("You must provide a date");
        }

        if (_executionTime is null)
        {
            return new BuildingResult.Failure("You must provide a execution time");
        }

        if (_value is null)
        {
            return new BuildingResult.Failure("You must provide a value");
        }
        
        var metric = new Metric(_date.Value, _executionTime.Value, _value.Value);
        return new BuildingResult.Success(metric);
    }
}