using System.ComponentModel.DataAnnotations;

namespace TSA.Presentation.Http.Models;

public sealed class ImportCsvRequest
{
    [Required]
    public IFormFile File { get; set; }
}