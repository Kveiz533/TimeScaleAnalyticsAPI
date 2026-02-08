using TSA.Application.Contracts.Files.Operations;

namespace TSA.Application.Contracts.Files;

public interface IFilesService
{
    Task<ImportCsv.Response> ImportCsvAsync(ImportCsv.Request request, CancellationToken cancellationToken);
}