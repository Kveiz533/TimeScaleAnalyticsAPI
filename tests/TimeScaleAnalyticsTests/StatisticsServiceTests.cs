using FluentAssertions;
using TSA.Application.Contracts.Statistics.Operations;
using TSA.Application.Services;
using TSA.Domain.ValueObjects;
using Xunit;

namespace TimeScaleAnalyticsTests;

public class StatisticsServiceTests
{
    private readonly StatisticsService _service;

    public StatisticsServiceTests()
    {
        _service = new StatisticsService();
    }

    [Fact]
    public void Calculate_WithValidMetrics_ShouldReturnCorrectAveragesAndValues()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var metrics = new List<Metric>
        {
            new(now, 1.0, 10.0),     
            new(now.AddSeconds(10), 2.0, 20.0),
            new(now.AddSeconds(20), 3.0, 30.0)
        };
        var request = new CalculateStatistics.Request(metrics);

        // Act
        var response = _service.CalculateStatistics(request);

        // Assert
        response.Should().BeOfType<CalculateStatistics.Response.Success>();
        var stats = ((CalculateStatistics.Response.Success)response).Statistic;

        stats.AverageValue.Should().Be(20.0);       
        stats.AverageExecutionTime.Should().Be(2.0); 
        stats.MaxValue.Should().Be(30.0);
        stats.MinValue.Should().Be(10.0);
        stats.MedianValue.Should().Be(20.0);
        stats.TimeDelta.Should().Be(20.0);           
        stats.FirstRunDate.Should().Be(now);
    }

    [Fact]
    public void Calculate_EvenNumberOfMetrics_ShouldReturnCorrectMedian()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var metrics = new List<Metric>
        {
            new(now, 1, 10),
            new(now, 1, 20),
            new(now, 1, 30),
            new(now, 1, 40)
        };
        var request = new CalculateStatistics.Request(metrics);

        // Act
        var response = _service.CalculateStatistics(request);

        // Assert
        var stats = ((CalculateStatistics.Response.Success)response).Statistic;
        stats.MedianValue.Should().Be(25.0);
    }

    [Fact]
    public void Calculate_UnsortedMetrics_ShouldStillReturnCorrectMedian()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var metrics = new List<Metric>
        {
            new(now, 1, 100),
            new(now, 1, 10),
            new(now, 1, 50)
        };
        var request = new CalculateStatistics.Request(metrics);

        // Act
        var response = _service.CalculateStatistics(request);

        // Assert
        var stats = ((CalculateStatistics.Response.Success)response).Statistic;
        stats.MedianValue.Should().Be(50.0);
    }

    [Fact]
    public void Calculate_EmptyList_ShouldReturnFailure()
    {
        // Arrange
        var metrics = new List<Metric>();
        var request = new CalculateStatistics.Request(metrics);

        // Act
        var response = _service.CalculateStatistics(request);

        // Assert
        response.Should().BeOfType<CalculateStatistics.Response.Failure>()
            .Which.Error.Should().Contain("No metrics provided for statistics calculation");
    }

    [Fact]
    public void Calculate_SingleMetric_ShouldReturnThatMetricValues()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var metrics = new List<Metric> { new(now, 5.5, 42.0) };
        var request = new CalculateStatistics.Request(metrics);

        // Act
        var response = _service.CalculateStatistics(request);

        // Assert
        var stats = ((CalculateStatistics.Response.Success)response).Statistic;
        stats.AverageValue.Should().Be(42.0);
        stats.MedianValue.Should().Be(42.0);
        stats.TimeDelta.Should().Be(0);
        stats.FirstRunDate.Should().Be(now);
    }
}