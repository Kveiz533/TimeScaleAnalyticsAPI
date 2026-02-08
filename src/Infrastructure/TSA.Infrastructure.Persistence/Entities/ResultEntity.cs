using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TSA.Infrastructure.Persistence.Entities;


[Table("Results")] 
public sealed class ResultEntity
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public string FileName { get; set; }
    
    public double TimeDelta { get; set; } 
    public DateTimeOffset FirstRunDate { get; set; } 
    public double AverageExecutionTime { get; set; }
    public double AverageValue { get; set; }
    public double MedianValue { get; set; } 
    public double MaxValue { get; set; } 
    public double MinValue { get; set; } 
}