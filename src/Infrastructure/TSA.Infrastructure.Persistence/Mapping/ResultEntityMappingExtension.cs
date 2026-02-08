using TSA.Domain.ValueObjects;
using TSA.Infrastructure.Persistence.Entities;

namespace TSA.Infrastructure.Persistence.Mapping;

public static class ResultEntityMappingExtension
{
    public static Statistic ToDomain(this ResultEntity entity)
    {
        return new Statistic(
            entity.TimeDelta,
            entity.FirstRunDate,
            entity.AverageExecutionTime,
            entity.AverageValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue);
    }

    public static ResultEntity ToEntity(this Statistic statistic, string fileName)
    {
        return new ResultEntity
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            TimeDelta = statistic.TimeDelta,
            FirstRunDate = statistic.FirstRunDate,
            
            AverageExecutionTime =  statistic.AverageExecutionTime,
            AverageValue = statistic.AverageValue,
            MedianValue = statistic.MedianValue,
            MaxValue = statistic.MaxValue ,
            MinValue = statistic.MinValue
        };
    }
}