import { Component, inject } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { MODAL_DATA, ModalRef } from '../modal-ref';
import { btnClass } from '@/src/app/shared/forms/ui';

export interface ConfirmationOptions {
  title?: string;
  message?: string;
  confirmText?: string;
  cancelText?: string;
  danger?: boolean;
}

@Component({
  selector: 'mg-confirmation-modal',
  imports: [TranslatePipe],
  template: `
    <div class="border-b border-white/10 px-5 py-4">
      <h2 class="text-2xl font-semibold">{{ options.title | translate }}</h2>
    </div>
    @if (options.message) {
      <div class="px-5 py-4 text-xl text-zinc-400">{{ options.message | translate }}</div>
    }
    <div class="flex justify-end gap-2 border-t border-white/10 px-5 py-3">
      <button type="button" [class]="btnClass('secondary')" (click)="ref.close(false)">
        {{ options.cancelText | translate }}
      </button>
      <button type="button" autofocus [class]="btnClass(options.danger ? 'danger' : 'primary')"
              (click)="ref.close(true)">
        {{ options.confirmText | translate }}
      </button>
    </div>
  `,
})
export class ConfirmationModalComponent {
  readonly ref = inject<ModalRef<boolean>>(ModalRef);
  readonly options: Required<Pick<ConfirmationOptions, 'title' | 'confirmText' | 'cancelText'>> &
    ConfirmationOptions = {
    title: 'modals.confirmation.title',
    confirmText: 'common.yes',
    cancelText: 'common.no',
    ...(inject(MODAL_DATA) as ConfirmationOptions | undefined),
  };

  protected readonly btnClass = btnClass;
}
