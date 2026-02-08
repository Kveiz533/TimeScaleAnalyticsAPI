using TSA.Application.Abstractions;
using TSA.Application.Abstractions.Queries;
using TSA.Application.Contracts.Results;
using TSA.Application.Contracts.Results.Operations;
using TSA.Application.Mapping;

namespace TSA.Application.Services;

public sealed class ResultsService : IResultsService
{
    private readonly IPersistenceContext _context;
    
    public ResultsService(IPersistenceContext context)
    {
        _context = context;
    }
    
    public async Task<GetResults.Response> GetResultsAsync(GetResults.Request request, CancellationToken cancellationToken)
    {
        var resultsQuery = new ResultsQuery.Builder()
            .WithFileName(request.FileName)
            .WithStartTimeFrom(request.StartTimeFrom)
            .WithStartTimeTo(request.StartTimeTo)
            .WithMaxAverageExecutionTime(request.MaxAverageExecutionTime)
            .WithMinAverageExecutionTime(request.MinAverageExecutionTime)
            .WithMaxAverageValue(request.MaxAverageValue)
            .WithMinAverageValue(request.MinAverageValue)
            .Build();
        
        var results = await _context.ResultsRepository.GetByFiltersAsync(resultsQuery, cancellationToken);

        return new GetResults.Response.Success(results.MapToDto());
    }
}