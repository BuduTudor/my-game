import { Component, inject } from '@angular/core';
import { ToastService, ToastVariant } from "@/src/app/shared/toasts/toast.service";

@Component({
  selector: 'mg-toasts-container',
  template: `
    <div class="pointer-events-none fixed top-4 right-4 z-60 flex w-80 flex-col gap-2">
      @for (toast of toastService.toasts(); track toast.id) {
        <div role="status"
             class="pointer-events-auto flex animate-toast-in items-start gap-3 rounded-lg border bg-zinc-900 p-3 text-sm shadow-lg"
             [class]="variantClasses(toast.variant)">
          <span class="flex-1 text-xl">{{ toast.message }}</span>
          <button type="button" class="text-zinc-500 hover:text-zinc-300 text-lg"
                  (click)="toastService.dismiss(toast.id)">X</button>
        </div>
      }
    </div>
  `,
})
export class ToastsContainerComponent {
  readonly toastService = inject(ToastService);

  private static readonly variants: Record<ToastVariant, string> = {
    success: 'border-emerald-500/40 bg-emerald-500/10 text-emerald-300',
    error: 'border-rose-500/40 bg-rose-500/10 text-rose-300',
    info: 'border-sky-500/40 bg-sky-500/10 text-sky-300',
    warning: 'border-neon-500/40 bg-neon-500/10 text-neon-300',
  };

  variantClasses(variant: ToastVariant): string {
    return ToastsContainerComponent.variants[variant];
  }
}
