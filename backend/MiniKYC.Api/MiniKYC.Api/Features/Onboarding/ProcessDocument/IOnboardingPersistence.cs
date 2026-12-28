namespace MiniKYC.Api.Features.Onboarding.ProcessDocument;

public interface IOnboardingPersistence
{
    Task<SavedOnboarding> SaveAsync(OnboardingRecord record, CancellationToken cancellationToken);
}
