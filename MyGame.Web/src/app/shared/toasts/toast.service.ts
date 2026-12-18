import { inject, Injectable, signal } from '@angular/core';
import { TranslateService, _ } from "@ngx-translate/core";

export type ToastVariant = 'success' | 'error' | 'info' | 'warning';

export interface Toast {
  id: number;
  variant: ToastVariant;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private static readonly MaxToasts = 5;

  private translateService = inject(TranslateService);

  private nextId = 0;
  private timeouts = new Map<number, ReturnType<typeof setTimeout>>();
  private readonly _toasts = signal<Toast[]>([]);
  readonly toasts = this._toasts.asReadonly();

  success(message: string, durationMs = 4000): void {
    this.add('success', message, durationMs);
  }

  error(message: string, durationMs = 6000): void {
    this.add('error', message, durationMs);
  }

  info(message: string, durationMs = 4000): void {
    this.add('info', message, durationMs);
  }

  dismiss(id: number): void {
    const timeout = this.timeouts.get(id);
    if (timeout != null) {
      clearTimeout(timeout);
      this.timeouts.delete(id);
    }

    this._toasts.update(toasts => toasts.filter(t => t.id !== id));
  }

  private add(variant: ToastVariant, message: string, durationMs: number): void {
    const id = this.nextId++;
    const translatedMessage = this.translateService.instant(_(message));
    this._toasts.update(toasts => {
      const next = [...toasts, { id, variant, message: translatedMessage }];
      return next.length > ToastService.MaxToasts
        ? next.slice(next.length - ToastService.MaxToasts)
        : next;
    });
    this.pruneTimeouts();

    this.timeouts.set(id, setTimeout(() => this.dismiss(id), durationMs));
  }

  private pruneTimeouts(): void {
    const alive = new Set(this._toasts().map(toast => toast.id));
    for (const [toastId, timeout] of this.timeouts) {
      if (!alive.has(toastId)) {
        clearTimeout(timeout);
        this.timeouts.delete(toastId);
      }
    }
  }
}
