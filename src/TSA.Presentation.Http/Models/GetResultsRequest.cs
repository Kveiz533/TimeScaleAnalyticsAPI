namespace TSA.Presentation.Http.Models;

public sealed class GetResultsRequest
{
    public string? FileName { get; set; }

    public DateTimeOffset? StartTimeFrom { get; set; }
    public DateTimeOffset? StartTimeTo { get; set; }

    public double? MinAverageValue { get; set; }
    public double? MaxAverageValue { get; set; }

    public double? MinAverageExecutionTime { get; set; }
    public double? MaxAverageExecutionTime { get; set; }
}