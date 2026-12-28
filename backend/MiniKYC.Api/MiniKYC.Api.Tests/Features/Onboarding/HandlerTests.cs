using MiniKYC.Api.Common.Errors;
using MiniKYC.Api.Features.Onboarding.ProcessDocument;
using MiniKYC.Api.Infrastructure.Ai;
using MiniKYC.Api.Infrastructure.Ocr;
using NSubstitute;

namespace MiniKYC.Api.Tests.Features.Onboarding;
public class HandlerTests
{
    private readonly IOcrClient _ocr = Substitute.For<IOcrClient>();
    private readonly IAiClient _ai = Substitute.For<IAiClient>();
    private readonly IOnboardingPersistence _persistence = Substitute.For<IOnboardingPersistence>();
    private readonly ProcessDocument.Command _command = new("ana@example.com", [1], "image/png");

    private Task<ProcessDocument.Response> HandleAsync() =>
        new ProcessDocument.Handler(_ocr, _ai, _persistence).HandleAsync(_command, CancellationToken.None);

    private void GivenOcrConfidence(double confidence) =>
        _ocr.ExtractTextAsync(default!, default!, default)
            .ReturnsForAnyArgs(new OcrResult([new OcrLine("ANA TORRES 70154892", confidence)]));

    private void GivenExtractedDocument(string? fullName, string? documentNumber) =>
        _ai.StructureAsync(default!, default)
            .ReturnsForAnyArgs(new ExtractedDocument(fullName, documentNumber, "DNI"));

    [Fact]
    public async Task HandleAsync_ReadableDocument_SavesAndReturnsData()
    {
        GivenOcrConfidence(0.95);
        GivenExtractedDocument(" Ana Torres ", "70154892");
        _persistence.SaveAsync(default!, default)
            .ReturnsForAnyArgs(new SavedOnboarding(7, new DateTime(2026, 1, 1)));

        var response = await HandleAsync();

        Assert.Equal(7, response.RequestId);
        Assert.Equal("Ana Torres", response.FullName);
        Assert.Equal(DateTimeKind.Utc, response.CreatedAt.Kind);
        await _persistence.Received(1).SaveAsync(
            new OnboardingRecord("ana@example.com", "Ana Torres", "70154892", "DNI", 0.95),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_LowConfidence_ThrowsWithoutCallingAi()
    {
        GivenOcrConfidence(0.30);

        await Assert.ThrowsAsync<UnreadableDocumentException>(HandleAsync);

        await _ai.DidNotReceiveWithAnyArgs().StructureAsync(default!, default);
    }

    [Theory]
    [InlineData(null, "70154892")]
    [InlineData("Ana Torres", null)]
    [InlineData("Ana Torres", "123456789012345678901")]
    public async Task HandleAsync_UnusableFields_ThrowsWithoutSaving(string? fullName, string? documentNumber)
    {
        GivenOcrConfidence(0.95);
        GivenExtractedDocument(fullName, documentNumber);

        await Assert.ThrowsAsync<UnreadableDocumentException>(HandleAsync);

        await _persistence.DidNotReceiveWithAnyArgs().SaveAsync(default!, default);
    }
}
