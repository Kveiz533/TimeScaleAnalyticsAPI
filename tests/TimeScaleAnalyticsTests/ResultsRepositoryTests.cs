using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TSA.Application.Abstractions.Queries;
using TSA.Domain.ValueObjects;
using TSA.Infrastructure.Persistence;
using TSA.Infrastructure.Persistence.Repositories;
using Xunit;

namespace TimeScaleAnalyticsTests;

public class ResultsRepositoryTests
{
    private readonly AppDbContext _context;
    private readonly ResultsRepository _repository;

    public ResultsRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options);
        _repository = new ResultsRepository(_context);
    }

    [Fact]
    public async Task Add_ShouldAddEntityToContext()
    {
        // Arrange
        var stat = new Statistic(10, DateTimeOffset.Now, 1, 1, 1, 1, 1);
        
        // Act
        _repository.Add(stat, "test.csv");
        await _context.SaveChangesAsync();

        // Assert
        _context.Results.Should().ContainSingle(x => x.FileName == "test.csv");
    }

    [Fact]
    public async Task GetByFiltersAsync_ShouldFilterByFileName()
    {
        // Arrange
        _repository.Add(new Statistic(0, DateTimeOffset.Now, 0, 0, 0, 0, 0), "file1.csv");
        _repository.Add(new Statistic(0, DateTimeOffset.Now, 0, 0, 0, 0, 0), "file2.csv");
        await _context.SaveChangesAsync();

        var query = ResultsQuery.Build(b => b.WithFileName("file1.csv"));

        // Act
        var result = await _repository.GetByFiltersAsync(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().TimeDelta.Should().Be(0);
    }
}