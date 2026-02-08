using TSA.Application.Contracts.Results.Operations;

namespace TSA.Application.Contracts.Results;

public interface IResultsService
{
    Task<GetResults.Response> GetResultsAsync(GetResults.Request request, CancellationToken cancellationToken);

}