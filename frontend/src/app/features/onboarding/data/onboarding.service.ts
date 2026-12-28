import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, timeout } from 'rxjs';
import { API_ENDPOINTS } from '../../../core/api.config';
import { OnboardingResult } from './onboarding.models';

// Longer than the API's own OCR and AI timeouts, so its error message arrives first.
export const REQUEST_TIMEOUT_MS = 120_000;

@Injectable({ providedIn: 'root' })
export class OnboardingService {
  private readonly http = inject(HttpClient);
  private readonly endpoints = inject(API_ENDPOINTS);

  process(email: string, document: File): Observable<OnboardingResult> {
    const body = new FormData();
    body.append('email', email);
    body.append('document', document);

    return this.http
      .post<OnboardingResult>(this.endpoints.onboardings, body)
      .pipe(timeout(REQUEST_TIMEOUT_MS));
  }
}
