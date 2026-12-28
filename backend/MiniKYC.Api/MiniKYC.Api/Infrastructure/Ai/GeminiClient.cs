using Google.GenAI;
using Google.GenAI.Types;
using MiniKYC.Api.Common.Errors;
using System.Text.Json;

namespace MiniKYC.Api.Infrastructure.Ai;

public sealed class GeminiClient(Client client, GeminiOptions options) : IAiClient
{
    private const string ServiceName = "AI";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public async Task<ExtractedDocument> StructureAsync(string ocrText, CancellationToken cancellationToken)
    {
        var config = new GenerateContentConfig
        {
            SystemInstruction = new Content { Parts = [new Part { Text = ExtractionPrompt.System }] },
            ResponseMimeType = "application/json",
            ResponseSchema = ExtractionPrompt.ResponseSchema,
            Temperature = 0,
        };

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);

        try
        {
            var response = await client.Models.GenerateContentAsync(
                options.Model, ocrText, config, timeout.Token);

            var json = response.Text;

            return string.IsNullOrWhiteSpace(json)
                ? throw new ExternalServiceException(ServiceName)
                : JsonSerializer.Deserialize<ExtractedDocument>(json, JsonOptions)
                    ?? throw new ExternalServiceException(ServiceName);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ExternalServiceTimeoutException(ServiceName, exception);
        }
        catch (Exception exception) when (exception is ClientError or ServerError or HttpRequestException or JsonException)
        {
            throw new ExternalServiceException(ServiceName, exception);
        }
    }
}
