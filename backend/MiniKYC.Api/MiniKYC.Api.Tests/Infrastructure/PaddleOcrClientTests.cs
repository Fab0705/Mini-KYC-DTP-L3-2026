using MiniKYC.Api.Common.Errors;
using MiniKYC.Api.Infrastructure.Ocr;
using System.Net;
using System.Text;

namespace MiniKYC.Api.Tests.Infrastructure;

public class PaddleOcrClientTests
{
    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
    }

    private static Task<OcrResult> ExtractAsync(HttpStatusCode status, string body = "")
    {
        var httpClient = new HttpClient(new StubHandler(status, body)) { BaseAddress = new Uri("http://ocr.test/") };
        return new PaddleOcrClient(httpClient).ExtractTextAsync([1], "image/png", CancellationToken.None);
    }

    [Fact]
    public async Task ExtractTextAsync_Success_ReadsLines()
    {
        var result = await ExtractAsync(HttpStatusCode.OK, """{"lines":[{"text":"ANA","confidence":0.9}]}""");

        Assert.Equal("ANA", result.FullText);
        Assert.Equal(0.9, result.AverageConfidence, 3);
    }

    [Fact]
    public async Task ExtractTextAsync_UnprocessableImage_ThrowsUnreadable() =>
        await Assert.ThrowsAsync<UnreadableDocumentException>(
            () => ExtractAsync(HttpStatusCode.UnprocessableEntity));

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "")]
    [InlineData(HttpStatusCode.OK, "not json")]
    public async Task ExtractTextAsync_BadResponse_ThrowsExternalService(HttpStatusCode status, string body) =>
        await Assert.ThrowsAsync<ExternalServiceException>(() => ExtractAsync(status, body));
}
