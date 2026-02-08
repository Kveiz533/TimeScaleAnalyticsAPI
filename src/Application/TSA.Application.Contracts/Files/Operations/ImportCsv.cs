using TSA.Application.Contracts.Files.Models;

namespace TSA.Application.Contracts.Files.Operations;

public static class ImportCsv
{
    public readonly record struct Request(Stream FileStream, string FileName);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(AddedMetricsDto AddedMetricsDto) : Response;

        public sealed record Failure(string Error) : Response;
    }
}