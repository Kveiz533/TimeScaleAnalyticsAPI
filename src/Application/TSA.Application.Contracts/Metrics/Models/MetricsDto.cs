namespace TSA.Application.Contracts.Metrics.Models;

public sealed record MetricsDto(
    DateTimeOffset Date,
    double ExecutionTime,
    double Value);