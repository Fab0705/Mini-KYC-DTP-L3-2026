using Microsoft.AspNetCore.Mvc;
using MiniKYC.Api.Common.Errors;
using MiniKYC.Api.Infrastructure.Ai;
using MiniKYC.Api.Infrastructure.Ocr;
using System.Net.Mail;

namespace MiniKYC.Api.Features.Onboarding.ProcessDocument;

public static class ProcessDocument
{
    public sealed record Command(string Email, byte[] Image, string ContentType);
    public sealed record Response(long RequestId, string Email, string FullName, string DocumentNumber, string? DocumentType, DateTime CreatedAt);
    public static class Validator
    {
        private const long MaxFileBytes = 5 * 1024 * 1024; // 5 MB
        private const int MaxEmailLength = 254;

        private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
        private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        public static IResult? Validate(string? email, IFormFile? document)
        {
            if (string.IsNullOrWhiteSpace(email)
                || email.Length > MaxEmailLength
                || !MailAddress.TryCreate(email, out var address)
                || address.Address != email)
                return Problem(StatusCodes.Status400BadRequest, "Enter a valid email address.");

            if (document is null || document.Length == 0)
                return Problem(StatusCodes.Status400BadRequest, "Attach an image of your identity document.");

            if (document.Length > MaxFileBytes)
                return Problem(StatusCodes.Status413PayloadTooLarge, "The image must be 5 MB or smaller.");

            return null;
        }

        public static string? DetectContentType(ReadOnlySpan<byte> content)
        {
            if (content.StartsWith(JpegSignature)) return "image/jpeg";
            if (content.StartsWith(PngSignature)) return "image/png";
            return null;
        }

        public static IResult Problem(int statusCode, string detail) =>
            Results.Problem(detail: detail, statusCode: statusCode, title: "Invalid request");
    }

    public sealed class Handler(IOcrClient ocrClient, IAiClient aiClient, IOnboardingPersistence persistence)
    {
        private const double MinimumOcrConfidence = 0.60;
        private const int MaxFullNameLength = 200;
        private const int MaxDocumentNumberLength = 20;
        private const int MaxDocumentTypeLength = 20;

        public async Task<Response> HandleAsync(Command command, CancellationToken cancellationToken)
        {
            var ocr = await ocrClient.ExtractTextAsync(command.Image, command.ContentType, cancellationToken);

            if (ocr.AverageConfidence < MinimumOcrConfidence)
                throw new UnreadableDocumentException();

            var document = await aiClient.StructureAsync(ocr.FullText, cancellationToken);
            var fullName = document.FullName?.Trim();
            var documentNumber = document.DocumentNumber?.Trim();

            if (string.IsNullOrEmpty(fullName) || fullName.Length > MaxFullNameLength
                || string.IsNullOrEmpty(documentNumber) || documentNumber.Length > MaxDocumentNumberLength)
                throw new UnreadableDocumentException();

            var documentType = document.DocumentType?.Length <= MaxDocumentTypeLength
                ? document.DocumentType
                : null;

            var saved = await persistence.SaveAsync(
                new OnboardingRecord(command.Email, fullName, documentNumber, documentType, ocr.AverageConfidence),
                cancellationToken);

            return new Response(
                saved.RequestId,
                command.Email,
                fullName,
                documentNumber,
                documentType,
                DateTime.SpecifyKind(saved.CreatedAt, DateTimeKind.Utc));
        }
    }

    public static class Endpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapPost("/api/onboardings", HandleAsync)
                .DisableAntiforgery()
                .WithName(nameof(ProcessDocument))
                .WithTags("Onboarding")
                .Produces<Response>(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status413PayloadTooLarge)
                .ProducesProblem(StatusCodes.Status415UnsupportedMediaType)
                .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
                .ProducesProblem(StatusCodes.Status502BadGateway)
                .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
                .ProducesProblem(StatusCodes.Status504GatewayTimeout);
        }

        public static async Task<IResult> HandleAsync([FromForm] string? email, IFormFile? document, Handler handler, CancellationToken cancellationToken)
        {
            email = email?.Trim();
            if (Validator.Validate(email, document) is { } error)
                return error;

            using var stream = new MemoryStream();
            await document!.CopyToAsync(stream, cancellationToken);
            var image = stream.ToArray();

            var contentType = Validator.DetectContentType(image);
            if (contentType is null)
                return Validator.Problem(StatusCodes.Status415UnsupportedMediaType, "Only JPG and PNG images are accepted.");

            var response = await handler.HandleAsync(new Command(email!, image, contentType), cancellationToken);

            return Results.Json(response, statusCode: StatusCodes.Status201Created);
        }
    }
}
