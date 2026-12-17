import { InjectionToken } from '@angular/core';
import { from, Observable } from 'rxjs';

export const MODAL_DATA = new InjectionToken<unknown>('MODAL_DATA');

export class ModalRef<TResult = unknown> {
  readonly id: number;
  readonly result: Promise<TResult | undefined>;

  private resolveResult!: (value: TResult | undefined) => void;
  private readonly onClose: () => void;
  private _isClosed = false;

  constructor(id: number, onClose: () => void) {
    this.id = id;
    this.onClose = onClose;
    this.result = new Promise<TResult | undefined>(resolve => (this.resolveResult = resolve));
  }

  get isClosed(): boolean {
    return this._isClosed;
  }

  afterClosed(): Observable<TResult | undefined> {
    return from(this.result);
  }

  close(result?: TResult): void {
    if (this._isClosed) return;
    this._isClosed = true;
    this.resolveResult(result);
    this.onClose();
  }

  dismiss(): void {
    this.close(undefined);
  }
}
