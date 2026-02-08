using SourceKit.Generators.Builder.Annotations;

namespace TSA.Application.Abstractions.Queries;


[GenerateBuilder]
public sealed partial record ResultsQuery(
    string? FileName = null,
    DateTimeOffset? StartTimeFrom = null,
    DateTimeOffset? StartTimeTo = null,
    double? MinAverageValue = null,
    double? MaxAverageValue = null,
    double? MinAverageExecutionTime = null,
    double? MaxAverageExecutionTime = null
    );