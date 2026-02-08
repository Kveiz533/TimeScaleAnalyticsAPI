using TSA.Infrastructure.Persistence.Entities;

namespace TSA.Infrastructure.Persistence.FilterExtensions;

public static class MetricEntityFilterExtensions
{
    public static IQueryable<MetricEntity> FilterByFileName(this IQueryable<MetricEntity> query, string? fileName)
    {
        return string.IsNullOrWhiteSpace(fileName) 
            ? query 
            : query.Where(m => m.FileName == fileName);
    }
}