import { InjectionToken } from '@angular/core';
import { environment } from '../../environments/environment';

/** Every backend route the app calls. Change the base URL in src/environments. */
export const API_ENDPOINTS = new InjectionToken('API_ENDPOINTS', {
  providedIn: 'root',
  factory: () => {
    const baseUrl = environment.apiBaseUrl.replace(/\/+$/, '');

    return {
      onboardings: `${baseUrl}/api/onboardings`,
    };
  },
});
