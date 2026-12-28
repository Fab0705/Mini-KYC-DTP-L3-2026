using MiniKYC.Api.Common.Errors;
using MiniKYC.Api.Features.Onboarding.ProcessDocument;
using MiniKYC.Api.Infrastructure;
using MiniKYC.Api.Infrastructure.Database;

DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExtractionServices(builder.Configuration);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing connection string: Default");
var allowedOrigin = builder.Configuration["ALLOWED_ORIGINS"]
    ?? throw new InvalidOperationException("Missing configuration value: ALLOWED_ORIGINS");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigin.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        .AllowAnyMethod()
        .AllowAnyHeader()));

builder.Services.AddExtractionServices(builder.Configuration);
builder.Services.AddSingleton(new MySqlConnectionFactory(connectionString));
builder.Services.AddScoped<IOnboardingPersistence, OnboardingPersistence>();
builder.Services.AddScoped<ProcessDocument.Handler>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Mini KYC API v1"));

ProcessDocument.Endpoint.Map(app);

app.Run();
