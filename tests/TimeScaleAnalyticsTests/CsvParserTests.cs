using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Options;
using TSA.Application.Abstractions.Parsers.ResultTypes;
using TSA.Application.Contracts.Options;
using TSA.Infrastructure.Parsing.Parsers;
using Xunit;

namespace TimeScaleAnalyticsTests;

public class CsvParserTests
{
    private readonly IOptions<MetricsOptions> _options;
    private readonly CsvParser _parser;

    public CsvParserTests()
    {
        // Arrange:
        var optionsValue = new MetricsOptions
        {
            MaxRowsPerImport = 10,
            MinRowsPerImport = 1
        };
        _options = Options.Create(optionsValue);
        _parser = new CsvParser(_options);
    }

    private Stream CreateStream(string content) 
        => new MemoryStream(Encoding.UTF8.GetBytes(content));

    [Fact]
    public async Task Parse_ValidCsv_ShouldReturnSuccessWithMetrics()
    {
        // Arrange
        var csvContent = "Date;ExecutionTime;Value\n" +
                         "2026-01-01T10-00-00.0000Z;1.5;100.0\n" +
                         "2026-01-01T11-00-00.0000Z;2.0;200.0";
        using var stream = CreateStream(csvContent);

        // Act
        var result = await _parser.Parse(stream, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ParsingResult.Success>()
            .Which.Metrics.Should().HaveCount(2);
        
        var firstMetric = ((ParsingResult.Success)result).Metrics.First();
        firstMetric.Value.Should().Be(100.0);
    }

    [Fact]
    public async Task Parse_TooManyRows_ShouldReturnFailure()
    {
        // Arrange
        var sb = new StringBuilder("Date;ExecutionTime;Value\n");
        for (int i = 0; i < 11; i++)
        {
            sb.AppendLine($"2026-01-01T10-00-00.0000Z;1;{i}");
        }
        using var stream = CreateStream(sb.ToString());

        // Act
        var result = await _parser.Parse(stream, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ParsingResult.Failure>()
            .Which.Error.Should().Contain("Too many rows");
    }

    [Fact]
    public async Task Parse_InvalidDateFormat_ShouldReturnFailureWithRowNumber()
    {
        // Arrange
        var csvContent = "Date;ExecutionTime;Value\n" +
                         "INVALID_DATE;1.5;100.0";
        using var stream = CreateStream(csvContent);

        // Act
        var result = await _parser.Parse(stream, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ParsingResult.Failure>()
            .Which.Error.Should().Contain("Wrong date format");
    }

    [Fact]
    public async Task Parse_NegativeValue_ShouldReturnFailure()
    {
        // Arrange
        var csvContent = "Date;ExecutionTime;Value\n" +
                         "2026-01-01T10-00-00.0000Z;1.5;-100.0";
        using var stream = CreateStream(csvContent);

        // Act
        var result = await _parser.Parse(stream, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ParsingResult.Failure>()
            .Which.Error.Should().Contain("negative");
    }

    [Fact]
    public async Task Parse_EmptyFile_ShouldReturnFailure()
    {
        // Arrange
        using var stream = CreateStream("");

        // Act
        var result = await _parser.Parse(stream, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ParsingResult.Failure>()
            .Which.Error.Should().Contain("empty");
    }

    [Fact]
    public async Task Parse_CanceledToken_ShouldThrowException()
    {
        // Arrange
        var csvContent = "Date;ExecutionTime;Value\n2026-01-01T10-00-00.0000Z;1;1";
        using var stream = CreateStream(csvContent);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        var act = async () => await _parser.Parse(stream, cts.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}