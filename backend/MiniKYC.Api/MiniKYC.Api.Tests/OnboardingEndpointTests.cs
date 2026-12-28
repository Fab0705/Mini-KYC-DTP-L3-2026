using MiniKYC.Api.Common.Errors;
using MiniKYC.Api.Features.Onboarding.ProcessDocument;
using MiniKYC.Api.Infrastructure.Ai;
using MiniKYC.Api.Infrastructure.Ocr;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace MiniKYC.Api.Tests;

public sealed class OnboardingEndpointTests : IDisposable
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly IOcrClient _ocr = Substitute.For<IOcrClient>();
    private readonly IAiClient _ai = Substitute.For<IAiClient>();
    private readonly IOnboardingPersistence _persistence = Substitute.For<IOnboardingPersistence>();
    private readonly WebApplicationFactory<Program> _factory;

    public OnboardingEndpointTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // Placeholder settings: every external dependency is replaced below.
            builder.UseSetting("ConnectionStrings:Default", "Server=unused");
            builder.UseSetting("ALLOWED_ORIGINS", "http://localhost:4200");
            builder.UseSetting("OCR_SERVICE_URL", "http://ocr.test");
            builder.UseSetting("GEMINI_API_KEY", "test-key");
            builder.UseSetting("GEMINI_MODEL", "test-model");
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(_ocr);
                services.AddSingleton(_ai);
                services.AddSingleton(_persistence);
            });
        });

        _ocr.ExtractTextAsync(default!, default!, default)
            .ReturnsForAnyArgs(new OcrResult([new OcrLine("ANA TORRES 70154892", 0.95)]));
        _ai.StructureAsync(default!, default)
            .ReturnsForAnyArgs(new ExtractedDocument("Ana Torres", "70154892", "DNI"));
        _persistence.SaveAsync(default!, default)
            .ReturnsForAnyArgs(new SavedOnboarding(1, DateTime.UtcNow));
    }

    public void Dispose() => _factory.Dispose();

    private Task<HttpResponseMessage> PostAsync(byte[] file)
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent("ana@example.com"), "email" },
            { new ByteArrayContent(file), "document", "id.png" }
        };

        return _factory.CreateClient().PostAsync("/api/onboardings", form);
    }

    [Fact]
    public async Task Post_ValidDocument_Returns201WithData()
    {
        var response = await PostAsync(Png);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ProcessDocument.Response>();
        Assert.Equal("70154892", body!.DocumentNumber);
    }

    [Fact]
    public async Task Post_UnsupportedFile_Returns415()
    {
        var response = await PostAsync("plain text"u8.ToArray());

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task Post_DatabaseDown_Returns503WithoutInternalDetails()
    {
        _persistence.SaveAsync(default!, default)
            .ThrowsAsyncForAnyArgs(new DatabaseUnavailableException(new Exception("secret host name")));

        var response = await PostAsync(Png);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.DoesNotContain("secret host name", await response.Content.ReadAsStringAsync());
    }
}
