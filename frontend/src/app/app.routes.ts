import { Routes } from '@angular/router';
import { OnboardingPage } from './features/onboarding/onboarding-page';

export const routes: Routes = [
  { path: '', component: OnboardingPage },
  { path: '**', redirectTo: '' },
];
