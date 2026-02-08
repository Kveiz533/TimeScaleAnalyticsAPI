using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Options;
using TSA.Application.Abstractions.Parsers;
using TSA.Application.Abstractions.Parsers.ResultTypes;
using TSA.Application.Contracts.Options;
using TSA.Domain.ValueObjects;
using TSA.Domain.ValueObjects.Builders;
using TSA.Domain.ValueObjects.ResultTypes;

namespace TSA.Infrastructure.Parsing.Parsers;

public sealed class CsvParser : IFileParser
{
    private readonly MetricsOptions _options;

    public CsvParser(IOptions<MetricsOptions> options)
    {
        _options = options.Value;
    }
    
    private readonly CsvConfiguration _config = new(CultureInfo.InvariantCulture)
    {
        Delimiter = ";", 
        HasHeaderRecord = true,
        TrimOptions = TrimOptions.Trim
    };

    private abstract record RowResult
    {
        private RowResult() {}

        public sealed record Success(Metric Metric) : RowResult;

        public sealed record Failure(string Error) : RowResult;
        
    }

    private RowResult ParseRow(CsvReader csv, MetricBuilder builder)
    {
        var date = csv.GetField("Date");
        var executionTime = csv.GetField("ExecutionTime");
        var value = csv.GetField("Value");

        if (string.IsNullOrWhiteSpace(date) || string.IsNullOrWhiteSpace(executionTime) || string.IsNullOrWhiteSpace(value))
        {
            return new RowResult.Failure("Not enough data");
        }
            
        builder.Reset();

        if (builder.WithDate(date) is SetArgumentResult.Failure withDateFailure) 
            return new RowResult.Failure(withDateFailure.Error);
            
        if (builder.WithExecutionTime(executionTime) is SetArgumentResult.Failure withExecutionTimeFailure) 
            return new RowResult.Failure(withExecutionTimeFailure.Error);
            
        if (builder.WithValue(value) is SetArgumentResult.Failure withValueFailure) 
            return new RowResult.Failure(withValueFailure.Error);


        var buildResult = builder.Build();
        
        return buildResult switch
        {
            BuildingResult.Success success => new RowResult.Success(success.Metric),
            BuildingResult.Failure failure => new RowResult.Failure(failure.Error),
            _ => new RowResult.Failure("Unknown error")
        };
    }
    
    public async Task<ParsingResult> Parse(Stream stream, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, _config);
        
        if (!csv.Read() || !csv.ReadHeader())
        {
            return new ParsingResult.Failure("File is empty or header is missing");
        }

        var metrics = new List<Metric>();
        var builder = new MetricBuilder(); 
        
        int rowCount = 0;

        while (await csv.ReadAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            rowCount++;

            if (rowCount > _options.MaxRowsPerImport)
            {
                return new ParsingResult.Failure("Too many rows");
            }
            

            var rowResult = ParseRow(csv, builder);

            if (rowResult is RowResult.Failure failure)
            {
                return new ParsingResult.Failure(failure.Error);
            }

            if (rowResult is RowResult.Success success)
            {
                metrics.Add(success.Metric);
            }
        }

        if (rowCount < _options.MinRowsPerImport)
        {
            return new ParsingResult.Failure("Not enough rows");
        }
        
        return new ParsingResult.Success(metrics);
    }
}