import { Component, computed, input, model, output, signal } from '@angular/core';
import { ACCEPTED_TYPES, formatFileSize } from '../data/document-file';

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

@Component({
  selector: 'app-upload-form',
  templateUrl: './upload-form.html',
})
export class UploadForm {
  readonly email = model('');
  readonly file = input<File | null>(null);
  readonly processing = input(false);
  readonly retry = input(false);

  readonly fileSelected = output<File>();
  readonly submitted = output<void>();

  protected readonly accept = ACCEPTED_TYPES.join(',');
  protected readonly dragging = signal(false);
  protected readonly emailTouched = signal(false);
  protected readonly emailValid = computed(() => EMAIL_PATTERN.test(this.email().trim()));
  protected readonly canSubmit = computed(
    () => this.emailValid() && this.file() !== null && !this.processing(),
  );
  protected readonly fileSize = computed(() => formatFileSize(this.file()?.size ?? 0));

  protected onPick(input: HTMLInputElement): void {
    this.select(input.files?.[0]);
    input.value = ''; // lets the same file be picked again
  }

  protected onDrag(event: DragEvent, active: boolean): void {
    event.preventDefault();
    this.dragging.set(active && !this.processing());
  }

  protected onDrop(event: DragEvent): void {
    this.onDrag(event, false);
    if (!this.processing()) this.select(event.dataTransfer?.files[0]);
  }

  protected onSubmit(event: Event): void {
    event.preventDefault();
    if (this.canSubmit()) this.submitted.emit();
  }

  private select(file: File | undefined): void {
    if (file) this.fileSelected.emit(file);
  }
}
