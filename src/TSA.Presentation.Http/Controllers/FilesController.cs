using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TSA.Application.Contracts.Files;
using TSA.Application.Contracts.Files.Models;
using TSA.Application.Contracts.Files.Operations;
using TSA.Presentation.Http.Models;

namespace TSA.Presentation.Http.Controllers;

[ApiController]
[Route("/api/files")]
public sealed class FilesController : ControllerBase
{
    private readonly IFilesService _filesService;
    
    public FilesController(IFilesService filesService)
    {
        _filesService = filesService;
    }
    
    [HttpPost("csv")]
    public async Task<ActionResult<AddedMetricsDto>> ImportCsv([FromForm] ImportCsvRequest httpRequest, CancellationToken cancellationToken)
    {
        if (httpRequest.File.Length == 0)
        {
            return BadRequest("File is empty"); 
        }
        
        await using var stream = httpRequest.File.OpenReadStream();
        var request = new ImportCsv.Request(stream, httpRequest.File.FileName);
        
        ImportCsv.Response response = await _filesService.ImportCsvAsync(request, cancellationToken);
        
        return response switch
        {
            ImportCsv.Response.Success success => Ok(success.AddedMetricsDto),
            ImportCsv.Response.Failure failure => BadRequest(failure.Error),
            _ => throw new UnreachableException(),
        };
    }
}