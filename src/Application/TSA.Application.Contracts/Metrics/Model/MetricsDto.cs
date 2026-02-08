namespace TSA.Application.Contracts.Metrics.Model;

public sealed record MetricsDto(
    DateTimeOffset Date,
    double ExecutionTime,
    double Value);