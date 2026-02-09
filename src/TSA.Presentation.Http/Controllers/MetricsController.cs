using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TSA.Application.Contracts.Metrics;
using TSA.Application.Contracts.Metrics.Models;
using TSA.Application.Contracts.Metrics.Operations;
using TSA.Presentation.Http.Models;

namespace TSA.Presentation.Http.Controllers;

[ApiController]
[Route("/api/metrics")]
public sealed class MetricsController : ControllerBase
{
    private readonly IMetricsService _metricsService;

    public MetricsController(IMetricsService resultsService)
    {
        _metricsService = resultsService;
    }

    [HttpGet("latest")]
    public async Task<ActionResult<MetricsDto>> GetLatestMetrics([FromQuery] MetricsRequest httpRequest, CancellationToken cancellationToken)
    {
        var request = new GetLatestMetrics.Request(httpRequest.FileName);
        
        GetLatestMetrics.Response response = await _metricsService.GetLatestMetricsAsync(request, cancellationToken);
        
        return response switch
        {
            GetLatestMetrics.Response.Success success => Ok(success.ValuesDto),
            GetLatestMetrics.Response.Failure failure => BadRequest(failure.Error),
            _ => throw new UnreachableException(),
        };
    }
}