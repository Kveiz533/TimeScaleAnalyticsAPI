using TSA.Application.Contracts.Statistics.Models;

namespace TSA.Application.Contracts.Results.Models;


public sealed record ResultsDto(IEnumerable<StatisticDto> Results);
