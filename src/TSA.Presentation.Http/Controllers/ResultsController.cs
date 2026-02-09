using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TSA.Application.Contracts.Results;
using TSA.Application.Contracts.Results.Models;
using TSA.Application.Contracts.Results.Operations;
using TSA.Presentation.Http.Mapping;
using TSA.Presentation.Http.Models;

namespace TSA.Presentation.Http.Controllers;

[ApiController]
[Route("/api/results")]
public sealed class ResultsController : ControllerBase
{
    private readonly IResultsService _resultsService;

    public ResultsController(IResultsService resultsService)
    {
        _resultsService = resultsService;
    }

    [HttpGet("filter")]
    public async Task<ActionResult<ResultsDto>> GetResults([FromQuery] GetResultsRequest httpRequest, CancellationToken cancellationToken)
    {
        var request = httpRequest.MapToApplicationRequest();
        
        GetResults.Response response = await _resultsService.GetResultsAsync(request, cancellationToken);
        
        return response switch
        {
            GetResults.Response.Success success => Ok(success.ResultsDto),
            GetResults.Response.Failure failure => BadRequest(failure.Error),
            _ => throw new UnreachableException(),
        };
    }
    
}