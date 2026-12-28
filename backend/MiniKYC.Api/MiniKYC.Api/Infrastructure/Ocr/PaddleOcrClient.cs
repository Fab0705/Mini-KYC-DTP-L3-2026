using MiniKYC.Api.Common.Errors;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MiniKYC.Api.Infrastructure.Ocr;

public sealed class PaddleOcrClient(HttpClient httpClient) : IOcrClient
{
    private const string ServiceName = "OCR";
    public async Task<OcrResult> ExtractTextAsync(byte[] image, string contentType, CancellationToken cancellationToken)
    {
        using var file = new ByteArrayContent(image);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        using var form = new MultipartFormDataContent { { file, "file", "document" } };

        try
        {
            using var response = await httpClient.PostAsync("/ocr", form, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity)
                throw new UnreadableDocumentException();

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<OcrResult>(cancellationToken: cancellationToken)
                ?? throw new ExternalServiceException(ServiceName);
        }
        catch (TimeoutRejectedException ex)
        {
            throw new ExternalServiceTimeoutException(ServiceName, ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or BrokenCircuitException or JsonException)
        {
            throw new ExternalServiceException(ServiceName, ex);
        }
    }
}
