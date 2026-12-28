import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ResultPanel } from './components/result-panel';
import { UploadForm } from './components/upload-form';
import { validateDocument } from './data/document-file';
import { toOnboardingError } from './data/onboarding-error';
import { OnboardingState } from './data/onboarding.models';
import { OnboardingService } from './data/onboarding.service';

@Component({
  selector: 'app-onboarding-page',
  imports: [UploadForm, ResultPanel],
  template: `
    <main class="mx-auto grid max-w-6xl gap-5 p-4 sm:p-5 md:grid-cols-[300px_1fr]">
      <app-upload-form
        [(email)]="email"
        [file]="file()"
        [processing]="state().status === 'processing'"
        [retry]="state().status === 'error'"
        (fileSelected)="selectFile($event)"
        (submitted)="process()"
      />
      <app-result-panel
        class="min-w-0"
        [state]="state()"
        [previewUrl]="previewUrl()"
        (restart)="reset()"
      />
    </main>
  `,
})
export class OnboardingPage {
  private readonly onboarding = inject(OnboardingService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly email = signal('');
  protected readonly file = signal<File | null>(null);
  protected readonly previewUrl = signal<string | null>(null);
  protected readonly state = signal<OnboardingState>({ status: 'idle' });

  constructor() {
    this.destroyRef.onDestroy(() => this.clearFile());
  }

  protected selectFile(file: File): void {
    this.clearFile();

    const error = validateDocument(file);
    if (error) {
      this.state.set({ status: 'error', error });
      return;
    }

    this.file.set(file);
    this.previewUrl.set(URL.createObjectURL(file));
    this.state.set({ status: 'idle' });
  }

  protected process(): void {
    const file = this.file();
    if (!file || this.state().status === 'processing') return;

    this.state.set({ status: 'processing' });

    this.onboarding
      .process(this.email().trim(), file)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => this.state.set({ status: 'success', result }),
        error: (failure: unknown) => {
          const error = toOnboardingError(failure);
          if (error.needsNewFile) this.clearFile();
          this.state.set({ status: 'error', error });
        },
      });
  }

  protected reset(): void {
    this.clearFile();
    this.email.set('');
    this.state.set({ status: 'idle' });
  }

  private clearFile(): void {
    const url = this.previewUrl();
    if (url) URL.revokeObjectURL(url);
    this.previewUrl.set(null);
    this.file.set(null);
  }
}
