using System.ComponentModel.DataAnnotations;

namespace TSA.Presentation.Http.Models;

public sealed class MetricsRequest
{
    [Required]
    public string FileName { get; set; }
}