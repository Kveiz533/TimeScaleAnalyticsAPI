using TSA.Application.Contracts.Results.Models;
using TSA.Domain.ValueObjects;

namespace TSA.Application.Mapping;

public static class ResultsMappingExtension
{
    public static ResultsDto MapToDto(this IEnumerable<Statistic> results)
    {
        return new ResultsDto(results.Select(statistic => statistic.MapToDto()));
    }
}