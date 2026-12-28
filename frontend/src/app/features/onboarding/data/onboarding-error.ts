import { HttpErrorResponse } from '@angular/common/http';
import { FILE_TOO_LARGE, UNSUPPORTED_FILE } from './document-file';
import { OnboardingError } from './onboarding.models';

const SERVICE_UNAVAILABLE: OnboardingError = {
  title: 'Service unavailable',
  message: 'We could not process your document right now. Please try again.',
  needsNewFile: false,
};

/** Turns any request failure into a message that is safe to show. */
export function toOnboardingError(failure: unknown): OnboardingError {
  if (!(failure instanceof HttpErrorResponse)) return SERVICE_UNAVAILABLE;

  switch (failure.status) {
    case 400:
      return {
        title: 'Check your information',
        // The API sends a ProblemDetails body with a readable "detail".
        message: failure.error?.detail ?? 'Check your email and image, then try again.',
        needsNewFile: false,
      };
    case 413:
      return FILE_TOO_LARGE;
    case 415:
      return UNSUPPORTED_FILE;
    case 422:
      return {
        title: 'We could not read your document',
        message:
          'The image looks blurry. Take a new photo in good light with the whole document visible.',
        needsNewFile: true,
      };
    default:
      return SERVICE_UNAVAILABLE;
  }
}
