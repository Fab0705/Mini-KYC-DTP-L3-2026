namespace MiniKYC.Api.Features.Onboarding.ProcessDocument;

public sealed record OnboardingRecord(string Email, string FullName, string DocumentNumber, string? DocumentType, double OcrConfidence);
public sealed record SavedOnboarding(long RequestId, DateTime CreatedAt);