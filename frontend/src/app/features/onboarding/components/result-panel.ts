import { DatePipe, PercentPipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import { OnboardingState } from '../data/onboarding.models';

const BADGES = {
  idle: null,
  processing: { label: 'Processing', classes: 'bg-warning-tint text-warning' },
  success: { label: 'Verified', classes: 'bg-success-tint text-success' },
  error: { label: 'Not processed', classes: 'bg-danger-tint text-danger' },
};

@Component({
  selector: 'app-result-panel',
  imports: [DatePipe, PercentPipe],
  templateUrl: './result-panel.html',
})
export class ResultPanel {
  readonly state = input.required<OnboardingState>();
  readonly previewUrl = input<string | null>(null);
  readonly restart = output<void>();

  protected readonly badge = computed(() => BADGES[this.state().status]);
}
