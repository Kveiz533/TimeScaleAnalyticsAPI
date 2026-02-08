using TSA.Application.Abstractions;
using TSA.Application.Abstractions.Parsers;
using TSA.Application.Abstractions.Parsers.ResultTypes;
using TSA.Application.Contracts.Files;
using TSA.Application.Contracts.Files.Operations;
using TSA.Application.Contracts.Statistics;
using TSA.Application.Contracts.Statistics.Operations;
using TSA.Application.Mapping;

namespace TSA.Application.Services;

public sealed class FilesService : IFilesService
{
    private readonly IPersistenceContext _context;
    private readonly IFileParser _fileParser;
    private readonly IStatisticsService _statisticsService;
    
    public FilesService(IPersistenceContext context, IFileParser fileParser, IStatisticsService statisticsService)
    {
        _context = context;
        _fileParser = fileParser;
        _statisticsService = statisticsService;
    }
    
    public async Task<ImportCsv.Response> ImportCsvAsync(ImportCsv.Request request, CancellationToken cancellationToken)
    {
        var parsingResponse  = await _fileParser.Parse(request.FileStream, cancellationToken);
        
        if (parsingResponse is ParsingResult.Failure failure)
        {
            return new ImportCsv.Response.Failure(failure.Error);
        }
        
        var metrics = ((ParsingResult.Success)parsingResponse).Metrics.ToList();
        var fileName = request.FileName;
        var statsResponse = _statisticsService.CalculateStatistics(new CalculateStatistics.Request(metrics));

        if (statsResponse is CalculateStatistics.Response.Failure statsResponseFailure)
        {
            return new ImportCsv.Response.Failure(statsResponseFailure.Error);
        }
        
        
        using var transaction = await _context.BeginTransactionAsync(cancellationToken);

        try
        {
            await _context.ValuesRepository.RemoveByFileNameAsync(fileName, cancellationToken);
            await _context.ResultsRepository.RemoveByFileNameAsync(fileName, cancellationToken);

            var statistic = ((CalculateStatistics.Response.Success)statsResponse).Statistic;

            _context.ValuesRepository.AddRange(metrics, fileName);
            _context.ResultsRepository.Add(statistic, fileName);

            await _context.SaveChangesAsync(cancellationToken);
            
            await transaction.CommitAsync(cancellationToken);

            return new ImportCsv.Response.Success(metrics.MapAddedMetricsToDto());
        }
        catch (Exception ex)
        {
            return new ImportCsv.Response.Failure(ex.Message);
        }
    }
}