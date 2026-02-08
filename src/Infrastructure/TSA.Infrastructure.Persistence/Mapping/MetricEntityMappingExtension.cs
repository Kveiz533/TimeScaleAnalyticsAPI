using TSA.Domain.ValueObjects;
using TSA.Infrastructure.Persistence.Entities;

namespace TSA.Infrastructure.Persistence.Mapping;

public static class MetricEntityMappingExtension
{
    public static Metric ToDomain(this MetricEntity entity)
    {
        return new Metric(
            entity.Date, 
            entity.ExecutionTime, 
            entity.Value);
    }  
    
    public static MetricEntity ToEntity(this Metric metric, string fileName)
    {
        return new MetricEntity
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            Date = metric.Date,
            Value = metric.Value,
            ExecutionTime = metric.ExecutionTime
        };
    }
}