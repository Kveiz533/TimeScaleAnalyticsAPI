using TSA.Application.Contracts.Statistics.Models;

namespace TSA.Application.Contracts.Results.Model;


public sealed record ResultsDto(IEnumerable<StatisticDto> Results);
