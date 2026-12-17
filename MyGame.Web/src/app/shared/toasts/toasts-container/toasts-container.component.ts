import { Component, inject } from '@angular/core';
import { ToastService, ToastVariant } from "@/src/app/shared/toasts/toast.service";

@Component({
  selector: 'mg-toasts-container',
  template: `
    <div class="pointer-events-none fixed top-4 right-4 z-60 flex w-80 flex-col gap-2">
      @for (toast of toastService.toasts(); track toast.id) {
        <div role="status"
             class="pointer-events-auto flex animate-toast-in items-start gap-3 rounded-lg border bg-white p-3 text-sm shadow-lg"
             [class]="variantClasses(toast.variant)">
          <span class="flex-1 text-xl">{{ toast.message }}</span>
          <button type="button" class="text-gray-400 hover:text-gray-600 text-lg"
                  (click)="toastService.dismiss(toast.id)">X</button>
        </div>
      }
    </div>
  `,
})
export class ToastsContainerComponent {
  readonly toastService = inject(ToastService);

  private static readonly variants: Record<ToastVariant, string> = {
    success: 'border-emerald-200 text-emerald-800',
    error: 'border-red-200 text-red-800',
    info: 'border-blue-200 text-blue-800',
    warning: 'border-amber-200 text-amber-800',
  };

  variantClasses(variant: ToastVariant): string {
    return ToastsContainerComponent.variants[variant];
  }
}
