using FluentAssertions;
using TSA.Domain.ValueObjects.Builders;
using TSA.Domain.ValueObjects.ResultTypes;
using Xunit;

namespace MetricBuilderTests;

public class MetricBuilderTests
{
    private readonly MetricBuilder _builder;

    public MetricBuilderTests()
    {
        _builder = new MetricBuilder();
    }

    [Fact]
    public void WithDate_ValidFormat_ShouldReturnSuccessWithBuilder()
    {
        // Arrange
        var validDate = "2025-01-01T10-00-00.0000Z";

        // Act
        var result = _builder.WithDate(validDate);

        // Assert
        result.Should().BeOfType<SetArgumentResult.Success>();
        
        var success = (SetArgumentResult.Success)result;
        success.Builder.Should().Be(_builder);
    }

    [Theory]
    [InlineData("2025-01-01")]           
    [InlineData("not-a-date")]           
    [InlineData("2025.01.01 10:00:00")]  
    public void WithDate_InvalidFormat_ShouldReturnFailure(string invalidDate)
    {
        // Act
        var result = _builder.WithDate(invalidDate);

        // Assert
        result.Should().BeOfType<SetArgumentResult.Failure>()
            .Which.Error.Should().Be("Wrong date format");
    }

    [Fact]
    public void WithExecutionTime_NegativeValue_ShouldReturnFailure()
    {
        // Act
        var result = _builder.WithExecutionTime("-5.5");

        // Assert
        result.Should().BeOfType<SetArgumentResult.Failure>()
            .Which.Error.Should().Contain("negative");
    }

    [Fact]
    public void WithValue_NonNumeric_ShouldReturnFailure()
    {
        // Act
        var result = _builder.WithValue("thousand");

        // Assert
        result.Should().BeOfType<SetArgumentResult.Failure>()
            .Which.Error.Should().Contain("must be a number");
    }

    [Fact]
    public void Build_WhenAllChainSuccess_ShouldReturnMetricSuccess()
    {
        // Arrange & Act
        var result = _builder
            .WithDate("2025-01-01T10-00-00.0000Z")
            .Should().BeOfType<SetArgumentResult.Success>().Which.Builder
            .WithExecutionTime("1.2")
            .Should().BeOfType<SetArgumentResult.Success>().Which.Builder
            .WithValue("100")
            .Should().BeOfType<SetArgumentResult.Success>().Which.Builder
            .Build();

        // Assert
        result.Should().BeOfType<BuildingResult.Success>()
            .Which.Metric.Value.Should().Be(100.0);
    }

    [Fact]
    public void Build_WithoutCallingRequiredMethods_ShouldReturnBuildingFailure()
    {
        // Arrange
        _builder.WithDate("2025-01-01T10-00-00.0000Z");
        // Пропускаем ExecutionTime и Value

        // Act
        var result = _builder.Build();

        // Assert
        result.Should().BeOfType<BuildingResult.Failure>()
            .Which.Error.Should().Contain("execution time");
    }
}