namespace MiniKYC.Api.Common.Errors;

public abstract class AppException(int statusCode, string title, string message, Exception?inner=null) : Exception(message, inner)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}

public sealed class UnreadableDocumentException()
    : AppException(StatusCodes.Status422UnprocessableEntity,
        "Unreadable document",
        "We could not read the document. Please upload a clearer image.");

public sealed class ExternalServiceException(string service, Exception? inner = null)
    : AppException(StatusCodes.Status502BadGateway,
        "External service failed",
        $"The {service} service could not process the request. Please try again.",
        inner);

public sealed class ExternalServiceTimeoutException(string service, Exception? inner = null)
    : AppException(StatusCodes.Status504GatewayTimeout,
        "External service timed out",
        $"The {service} service took too long to respond. Please try again.",
        inner);

public sealed class DatabaseUnavailableException(Exception? inner = null)
    : AppException(StatusCodes.Status503ServiceUnavailable,
        "Service unavailable",
        "We could not save your request. Please try again later.",
        inner);
