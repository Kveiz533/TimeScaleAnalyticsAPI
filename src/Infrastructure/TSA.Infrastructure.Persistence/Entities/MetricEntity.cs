using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TSA.Infrastructure.Persistence.Entities;

[Table("Values")] 
public sealed class MetricEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public string FileName { get; set; }

    public DateTimeOffset Date { get; set; } 
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}