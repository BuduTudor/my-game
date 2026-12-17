import { computed, inject, Injectable, Injector, signal, Type } from '@angular/core';
import { DOCUMENT } from '@angular/common';
import { MODAL_DATA, ModalRef } from './modal-ref';
import {
  ConfirmationModalComponent,
  ConfirmationOptions
} from './confirmation-modal/confirmation-modal.component';

export type ModalSize = 'sm' | 'md' | 'lg' | 'xl';

export interface ModalOptions<TData = unknown> {
  /** Available in the content component via `inject(MODAL_DATA)`. */
  data?: TData;
  size?: ModalSize;
  /** Default: true */
  closeOnBackdropClick?: boolean;
  /** Default: true */
  closeOnEscape?: boolean;
  /** Accessible label for the dialog (translated text). */
  ariaLabel?: string;
}

export interface ModalInstance {
  ref: ModalRef<unknown>;
  component: Type<unknown>;
  injector: Injector;
  size: ModalSize;
  closeOnBackdropClick: boolean;
  closeOnEscape: boolean;
  ariaLabel: string | null;
}

@Injectable({ providedIn: 'root' })
export class ModalService {
  private readonly injector = inject(Injector);
  private readonly document = inject(DOCUMENT);

  private nextId = 0;
  private readonly _modals = signal<ModalInstance[]>([]);

  readonly modals = this._modals.asReadonly();
  readonly topModal = computed(() => this._modals().at(-1));

  open<TResult = unknown, TData = unknown>(
    component: Type<unknown>,
    options: ModalOptions<TData> = {}
  ): ModalRef<TResult> {
    const id = this.nextId++;
    const previouslyFocused = this.document.activeElement as HTMLElement | null;

    const ref = new ModalRef<TResult>(id, () => {
      this._modals.update(modals => modals.filter(m => m.ref.id !== id));
      previouslyFocused?.focus?.();
    });

    const injector = Injector.create({
      parent: this.injector,
      providers: [
        { provide: ModalRef, useValue: ref },
        { provide: MODAL_DATA, useValue: options.data },
      ],
    });

    this._modals.update(modals => [
      ...modals,
      {
        ref: ref as ModalRef<unknown>,
        component,
        injector,
        size: options.size ?? 'md',
        closeOnBackdropClick: options.closeOnBackdropClick ?? true,
        closeOnEscape: options.closeOnEscape ?? true,
        ariaLabel: options.ariaLabel ?? null,
      },
    ]);

    return ref;
  }

  async confirm(options: ConfirmationOptions = {}): Promise<boolean> {
    const ref = this.open<boolean, ConfirmationOptions>(ConfirmationModalComponent, {
      data: options,
      size: 'sm',
      closeOnBackdropClick: false,
    });
    return (await ref.result) === true;
  }

  closeAll(): void {
    [...this._modals()].reverse().forEach(m => m.ref.dismiss());
  }
}
