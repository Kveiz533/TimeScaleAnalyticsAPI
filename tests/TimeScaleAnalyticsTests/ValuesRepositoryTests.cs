using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TSA.Application.Abstractions.Queries;
using TSA.Domain.ValueObjects;
using TSA.Infrastructure.Persistence;
using TSA.Infrastructure.Persistence.Repositories;
using Xunit;

namespace TimeScaleAnalyticsTests;

public class ValuesRepositoryTests
{
    private readonly AppDbContext _context;
    private readonly ValuesRepository _repository;

    public ValuesRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options);
        _repository = new ValuesRepository(_context);
    }

    [Fact]
    public async Task GetLatestMetricsAsync_ShouldReturnOnlySpecifiedLimit()
    {
        // Arrange
        var fileName = "limit_test.csv";
        var metrics = new List<Metric>();
        for (int i = 1; i <= 15; i++)
        {
            metrics.Add(new Metric(DateTimeOffset.Now.AddMinutes(i), 1, i));
        }
        
        _repository.AddRange(metrics, fileName);
        await _context.SaveChangesAsync();

        var query = ValuesQuery.Build(b => b.WithFileName(fileName).WithLatestMetricsLimit(10));

        // Act
        var result = await _repository.GetLatestMetricsAsync(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(10);
        result.First().Value.Should().Be(15);
    }
}