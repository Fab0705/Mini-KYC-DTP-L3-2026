/** Body of a successful POST /api/onboardings. */
export interface OnboardingResult {
  requestId: number;
  email: string;
  fullName: string;
  documentNumber: string;
  documentType: string | null;
  createdAt: string;
  /** Between 0 and 1. The row is hidden while the API does not send it. */
  ocrConfidence?: number;
}

export interface OnboardingError {
  title: string;
  message: string;
  /** True when the user has to pick another image; false when retrying the same one can work. */
  needsNewFile: boolean;
}

export type OnboardingState =
  | { status: 'idle' }
  | { status: 'processing' }
  | { status: 'success'; result: OnboardingResult }
  | { status: 'error'; error: OnboardingError };
