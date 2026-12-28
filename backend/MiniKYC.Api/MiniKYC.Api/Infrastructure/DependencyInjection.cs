using Google.GenAI;
using MiniKYC.Api.Infrastructure.Ai;
using MiniKYC.Api.Infrastructure.Ocr;

namespace MiniKYC.Api.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddExtractionServices(this IServiceCollection services, IConfiguration configuration)
    {
        var ocrUrl = Require(configuration, "OCR_SERVICE_URL");
        var gemini = new GeminiOptions
        {
            ApiKey = Require(configuration, "GEMINI_API_KEY"),
            Model = Require(configuration, "GEMINI_MODEL")
        };

        services.AddHttpClient<IOcrClient, PaddleOcrClient>(client =>
        {
            client.BaseAddress = new Uri(ocrUrl.TrimEnd('/') + "/");
            client.Timeout = System.Threading.Timeout.InfiniteTimeSpan;
        })
            .AddStandardResilienceHandler(options =>
            {
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(30);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(70);
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
                options.Retry.MaxRetryAttempts = 1;
            });

        services.AddSingleton(gemini);
        services.AddSingleton(_ => new Client(apiKey: gemini.ApiKey));
        services.AddScoped<IAiClient, GeminiClient>();

        return services;
    }

    private static string Require(IConfiguration configuration, string key) =>
        string.IsNullOrWhiteSpace(configuration[key])
            ? throw new InvalidOperationException($"Missing configuration value: {key}")
            : configuration[key]!;
}
