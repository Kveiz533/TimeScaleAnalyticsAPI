using TSA.Application.Abstractions.Parsers.ResultTypes;

namespace TSA.Application.Abstractions.Parsers;

public interface IFileParser
{
    Task<ParsingResult> Parse(Stream stream, CancellationToken cancellationToken);
}