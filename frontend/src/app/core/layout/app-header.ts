import { Component } from '@angular/core';

@Component({
  selector: 'app-header',
  template: `
    <header class="border-b border-line bg-white">
      <div class="mx-auto flex max-w-6xl items-center gap-4 px-4 py-3.5 sm:px-6">
        <p class="text-base font-extrabold tracking-[0.1em] text-brand" aria-label="Fractal">
          <span aria-hidden="true">
            FR<span class="text-accent">A</span>CT<span class="text-accent">A</span>L
          </span>
        </p>
        <h1 class="border-l border-field pl-4 text-sm font-semibold text-brand-dark">
          Digital Onboarding · KYC
        </h1>
        <div class="ml-auto hidden items-center gap-2 sm:flex">
          <span class="text-xs text-muted">Operator</span>
          <span
            class="grid size-[30px] place-items-center rounded-full bg-brand text-xs font-bold text-white"
            aria-hidden="true"
          >
            OP
          </span>
        </div>
      </div>
    </header>
  `,
})
export class AppHeader {}
