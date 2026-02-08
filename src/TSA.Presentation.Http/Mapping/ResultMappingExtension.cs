using TSA.Application.Contracts.Results.Operations;
using TSA.Presentation.Http.Models;

namespace TSA.Presentation.Http.Mapping;

public static class ResultMappingExtension
{
    public static GetResults.Request MapToApplicationRequest(this GetResultsRequest httpRequest)
    {
        return new GetResults.Request(
            FileName: httpRequest.FileName,
            StartTimeFrom: httpRequest.StartTimeFrom,
            StartTimeTo: httpRequest.StartTimeTo,
            MinAverageValue: httpRequest.MinAverageValue,
            MaxAverageValue: httpRequest.MaxAverageValue,
            MinAverageExecutionTime: httpRequest.MinAverageExecutionTime,
            MaxAverageExecutionTime: httpRequest.MaxAverageExecutionTime
        );
    }
}
