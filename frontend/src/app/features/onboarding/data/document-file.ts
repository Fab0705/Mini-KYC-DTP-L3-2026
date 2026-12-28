import { OnboardingError } from './onboarding.models';

export const ACCEPTED_TYPES = ['image/jpeg', 'image/png'];
export const MAX_FILE_BYTES = 5 * 1024 * 1024;

export const UNSUPPORTED_FILE: OnboardingError = {
  title: 'Unsupported file',
  message: 'Only JPG or PNG images are accepted.',
  needsNewFile: true,
};

export const FILE_TOO_LARGE: OnboardingError = {
  title: 'File too large',
  message: 'The image must be 5 MB or smaller.',
  needsNewFile: true,
};

/** Quick feedback only: the API repeats these checks. */
export function validateDocument(file: File): OnboardingError | null {
  if (!ACCEPTED_TYPES.includes(file.type)) return UNSUPPORTED_FILE;
  if (file.size > MAX_FILE_BYTES) return FILE_TOO_LARGE;
  return null;
}

export function formatFileSize(bytes: number): string {
  return bytes < 1024 * 1024
    ? `${Math.max(1, Math.round(bytes / 1024))} KB`
    : `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}
