namespace MiniKYC.Api.Infrastructure.Ocr;

public interface IOcrClient
{
    Task<OcrResult> ExtractTextAsync(byte[] image, string contentType, CancellationToken cancellationToken);
}
