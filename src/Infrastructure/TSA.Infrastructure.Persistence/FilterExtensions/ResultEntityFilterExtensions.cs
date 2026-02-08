using TSA.Infrastructure.Persistence.Entities;

namespace TSA.Infrastructure.Persistence.FilterExtensions;

public static class ResultEntityFilterExtensions
{
    public static IQueryable<ResultEntity> FilterByFileName(this IQueryable<ResultEntity> query, string? fileName)
    {
        return string.IsNullOrWhiteSpace(fileName) 
            ? query 
            : query.Where(r => r.FileName == fileName);
    }

    public static IQueryable<ResultEntity> FilterByStartTime(this IQueryable<ResultEntity> query, DateTimeOffset? from, DateTimeOffset? to)
    {
        if (from.HasValue) query = query.Where(r => r.FirstRunDate >= from.Value);
        if (to.HasValue) query = query.Where(r => r.FirstRunDate <= to.Value);
        return query;
    }

    public static IQueryable<ResultEntity> FilterByAverageValue(this IQueryable<ResultEntity> query, double? min, double? max)
    {
        if (min.HasValue) query = query.Where(r => r.AverageValue >= min.Value);
        if (max.HasValue) query = query.Where(r => r.AverageValue <= max.Value);
        return query;
    }

    public static IQueryable<ResultEntity> FilterByExecutionTime(this IQueryable<ResultEntity> query, double? min, double? max)
    {
        if (min.HasValue) query = query.Where(r => r.AverageExecutionTime >= min.Value);
        if (max.HasValue) query = query.Where(r => r.AverageExecutionTime <= max.Value);
        return query;
    }
}