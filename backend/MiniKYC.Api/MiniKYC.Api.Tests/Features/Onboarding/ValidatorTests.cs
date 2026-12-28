using Microsoft.AspNetCore.Http;
using MiniKYC.Api.Features.Onboarding.ProcessDocument;

namespace MiniKYC.Api.Tests.Features.Onboarding;
public class ValidatorTests
{
    private const int FiveMegabytes = 5 * 1024 * 1024;

    private static IFormFile FileOfSize(long length) =>
        new FormFile(Stream.Null, 0, length, "document", "id.png");

    private static int? StatusOf(IResult? result) => (result as IStatusCodeHttpResult)?.StatusCode;

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("Ana <ana@example.com>")]
    public void Validate_InvalidEmail_Returns400(string? email)
    {
        var result = ProcessDocument.Validator.Validate(email, FileOfSize(10));

        Assert.Equal(400, StatusOf(result));
    }

    [Fact]
    public void Validate_MissingFile_Returns400()
    {
        var result = ProcessDocument.Validator.Validate("ana@example.com", null);

        Assert.Equal(400, StatusOf(result));
    }

    [Fact]
    public void Validate_FileOverFiveMegabytes_Returns413()
    {
        var result = ProcessDocument.Validator.Validate("ana@example.com", FileOfSize(FiveMegabytes + 1));

        Assert.Equal(413, StatusOf(result));
    }

    [Fact]
    public void Validate_ValidInput_ReturnsNull()
    {
        var result = ProcessDocument.Validator.Validate("ana@example.com", FileOfSize(FiveMegabytes));

        Assert.Null(result);
    }

    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, "image/jpeg")]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, "image/png")]
    [InlineData(new byte[] { 0x25, 0x50, 0x44, 0x46 }, null)]
    public void DetectContentType_UsesFileSignature(byte[] content, string? expected)
    {
        Assert.Equal(expected, ProcessDocument.Validator.DetectContentType(content));
    }
}
