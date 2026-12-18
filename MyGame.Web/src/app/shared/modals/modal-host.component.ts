import { Component, effect, HostListener, inject } from '@angular/core';
import { DOCUMENT, NgComponentOutlet } from '@angular/common';
import { ModalService, ModalSize } from './modal.service';
import { ModalDialogDirective } from './modal-dialog.directive';

@Component({
  selector: 'mg-modal-host',
  imports: [NgComponentOutlet, ModalDialogDirective],
  template: `
    @for (modal of modalService.modals(); track modal.ref.id; let isTop = $last) {
      <div class="fixed inset-0 z-50 flex items-center justify-center overflow-y-auto bg-black/60 p-4"
           [attr.aria-hidden]="isTop ? null : 'true'"
           (mousedown)="onBackdropMouseDown($event, modal.ref.id)">
        <div mgModalDialog
             role="dialog"
             aria-modal="true"
             tabindex="-1"
             [attr.aria-label]="modal.ariaLabel"
             class="animate-modal-in w-full rounded-xl border border-white/10 bg-zinc-900 text-zinc-100 shadow-2xl outline-none"
             [class]="sizeClasses[modal.size]">
          <ng-container *ngComponentOutlet="modal.component; injector: modal.injector" />
        </div>
      </div>
    }
  `,
})
export class ModalHostComponent {
  readonly modalService = inject(ModalService);
  private readonly document = inject(DOCUMENT);

  readonly sizeClasses: Record<ModalSize, string> = {
    sm: 'max-w-sm',
    md: 'max-w-lg',
    lg: 'max-w-3xl',
    xl: 'max-w-5xl',
  };

  constructor() {
    effect(() => {
      this.document.body.classList.toggle('overflow-hidden', this.modalService.modals().length > 0);
    });
  }

  @HostListener('document:keydown.escape', ['$event'])
  onEscape(event: Event): void {
    const top = this.modalService.topModal();
    if (!top || event.defaultPrevented || !top.closeOnEscape) return;
    event.preventDefault();
    top.ref.dismiss();
  }

  onBackdropMouseDown(event: MouseEvent, id: number): void {
    if (event.target !== event.currentTarget) return;
    const modal = this.modalService.modals().find(m => m.ref.id === id);
    if (modal?.closeOnBackdropClick) modal.ref.dismiss();
  }
}
