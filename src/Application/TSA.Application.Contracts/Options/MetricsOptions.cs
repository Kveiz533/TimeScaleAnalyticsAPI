using System.ComponentModel.DataAnnotations;

namespace TSA.Application.Contracts.Options;

public sealed class MetricsOptions
{
    [Range(1, 100)]
    public int LatestMetricsLimit { get; set; }
    
    [Range(1, 50000)]
    public int MaxRowsPerImport { get; set; }
    
    [Range(0, 100)]
    public int MinRowsPerImport { get; set; }
}