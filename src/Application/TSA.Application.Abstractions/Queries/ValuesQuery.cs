using SourceKit.Generators.Builder.Annotations;

namespace TSA.Application.Abstractions.Queries;


[GenerateBuilder]
public sealed partial record ValuesQuery(string FileName, int LatestMetricsLimit);
