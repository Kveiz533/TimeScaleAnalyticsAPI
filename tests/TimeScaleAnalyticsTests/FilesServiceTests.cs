using FluentAssertions;
using NSubstitute;
using TSA.Application.Abstractions;
using TSA.Application.Abstractions.Parsers;
using TSA.Application.Abstractions.Parsers.ResultTypes;
using TSA.Application.Contracts.Files.Operations;
using TSA.Application.Contracts.Statistics;
using TSA.Application.Contracts.Statistics.Operations;
using TSA.Application.Services;
using TSA.Domain.ValueObjects;
using Xunit;

namespace TimeScaleAnalyticsTests;

public class FilesServiceTests
{
    private readonly IPersistenceContext _context;
    private readonly IFileParser _fileParser;
    private readonly IStatisticsService _statisticsService;
    private readonly FilesService _service;

    public FilesServiceTests()
    {
        _context = Substitute.For<IPersistenceContext>();
        _fileParser = Substitute.For<IFileParser>();
        _statisticsService = Substitute.For<IStatisticsService>();
        
        _service = new FilesService(_context, _fileParser, _statisticsService);
    }

    [Fact]
    public async Task ImportCsvAsync_WhenParserFails_ShouldReturnFailure()
    {
        // Arrange
        var request = new ImportCsv.Request(Stream.Null, "test.csv");
        _fileParser.Parse(Arg.Any<Stream>(), Arg.Any<CancellationToken>())
            .Returns(new ParsingResult.Failure("Parsing error"));

        // Act
        var result = await _service.ImportCsvAsync(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ImportCsv.Response.Failure>()
            .Which.Error.Should().Be("Parsing error");
        
        await _context.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ImportCsvAsync_WhenSuccess_ShouldCommitTransaction()
    {
        // Arrange
        var request = new ImportCsv.Request(Stream.Null, "test.csv");
        var metrics = new List<Metric> { new(DateTimeOffset.Now, 1, 1) };
        var statistic = new Statistic(0, DateTimeOffset.Now, 1, 1, 1, 1, 1);

        _fileParser.Parse(Arg.Any<Stream>(), Arg.Any<CancellationToken>())
            .Returns(new ParsingResult.Success(metrics));
            
        _statisticsService.CalculateStatistics(Arg.Any<CalculateStatistics.Request>())
            .Returns(new CalculateStatistics.Response.Success(statistic));

        // Act
        await _service.ImportCsvAsync(request, CancellationToken.None);

        // Assert
        _context.ValuesRepository.Received().AddRange(Arg.Any<IEnumerable<Metric>>(), "test.csv");
        _context.ResultsRepository.Received().Add(statistic, "test.csv");
        
        await _context.Received().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}