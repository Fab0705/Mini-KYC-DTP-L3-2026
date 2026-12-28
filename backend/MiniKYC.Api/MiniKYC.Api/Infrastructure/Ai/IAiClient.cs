namespace MiniKYC.Api.Infrastructure.Ai;

public interface IAiClient
{
    Task<ExtractedDocument> StructureAsync(string ocrText, CancellationToken cancellationToken);
}

public sealed record ExtractedDocument(string? FullName, string? DocumentNumber, string? DocumentType);

public sealed class GeminiOptions
{
    public required string ApiKey { get; init; }
    public required string Model { get; init; }
}