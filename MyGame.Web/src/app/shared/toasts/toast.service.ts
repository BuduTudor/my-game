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
  private translateService = inject(TranslateService);

  private nextId = 0;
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
    this._toasts.update(toasts => toasts.filter(t => t.id !== id));
  }

  private add(variant: ToastVariant, message: string, durationMs: number): void {
    const id = this.nextId++;
    const translatedMessage = this.translateService.instant(_(message));
    this._toasts.update(toasts => [...toasts, { id, variant, message: translatedMessage }]);
    setTimeout(() => this.dismiss(id), durationMs);
  }
}
